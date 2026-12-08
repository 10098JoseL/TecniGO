using System.Data;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using TecniGo.Api.Common.Persistence;
using TecniGo.Api.Common.Realtime;
using TecniGo.Api.Contracts;
using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Features.Proposals;

public sealed class AcceptProposalValidator : AbstractValidator<AcceptProposalRequest>
{
    public AcceptProposalValidator() => RuleFor(x => x.ClientId).NotEmpty();
}

public sealed class AcceptProposalHandler(AppDbContext db, IValidator<AcceptProposalRequest> validator, IMarketplaceNotifier notifier)
{
    public async Task<Result<AcceptProposalResponse>> HandleAsync(Guid requestId, Guid proposalId, AcceptProposalRequest command, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return Result<AcceptProposalResponse>.Failure("validation_failed", string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)));

        Guid technicianId;
        await using (var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable, ct))
        {
            try
            {
                var request = await db.ServiceRequests.SingleOrDefaultAsync(x => x.Id == requestId, ct);
                if (request is null)
                    return Result<AcceptProposalResponse>.Failure("request_not_found", "The service request was not found.");
                if (request.ClientId != command.ClientId)
                    return Result<AcceptProposalResponse>.Failure("forbidden", "Only the client who created the request can accept a proposal.");
                if (request.Status != RequestStatus.Requested)
                    return Result<AcceptProposalResponse>.Failure("request_already_assigned", "The request is no longer open.");

                var proposal = await db.Proposals.SingleOrDefaultAsync(x => x.Id == proposalId && x.RequestId == requestId, ct);
                if (proposal is null)
                    return Result<AcceptProposalResponse>.Failure("proposal_not_found", "The proposal was not found for this request.");
                if (proposal.Status != ProposalStatus.Pending)
                    return Result<AcceptProposalResponse>.Failure("proposal_not_pending", "Only a pending proposal can be accepted.");

                technicianId = proposal.TechnicianId;
                proposal.Status = ProposalStatus.Accepted;
                request.AssignedTechnicianId = technicianId;
                request.Status = RequestStatus.Accepted;

                var otherPending = await db.Proposals
                    .Where(x => x.RequestId == requestId && x.Id != proposalId && x.Status == ProposalStatus.Pending)
                    .ToListAsync(ct);
                foreach (var other in otherPending) other.Status = ProposalStatus.Rejected;

                await db.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);
            }
            catch (Exception ex) when (IsDatabaseConflict(ex))
            {
                return Result<AcceptProposalResponse>.Failure("request_already_assigned", "Another proposal was accepted first. Refresh the request and try again.");
            }
        }

        // Notify only after commit so consumers never observe an uncommitted assignment.
        await notifier.ProposalAcceptedAsync(command.ClientId, technicianId, requestId, ct);
        return Result<AcceptProposalResponse>.Success(new(requestId, proposalId, technicianId, RequestStatus.Accepted));
    }

    private static bool IsDatabaseConflict(Exception exception)
    {
        var postgresException = exception switch
        {
            PostgresException direct => direct,
            DbUpdateException { InnerException: PostgresException inner } => inner,
            _ => null
        };
        return postgresException?.SqlState is "40001" or "23505";
    }
}

public static class AcceptProposalEndpoint
{
    public static RouteGroupBuilder MapAcceptProposal(this RouteGroupBuilder group)
    {
        group.MapPost("/{requestId:guid}/proposals/{proposalId:guid}/accept", async (
            Guid requestId, Guid proposalId, AcceptProposalRequest request, AcceptProposalHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(requestId, proposalId, request, ct);
            if (result.IsSuccess) return Results.Ok(result.Value);
            var status = result.Error!.Code switch
            {
                "validation_failed" => StatusCodes.Status422UnprocessableEntity,
                "request_not_found" or "proposal_not_found" => StatusCodes.Status404NotFound,
                "forbidden" => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status409Conflict
            };
            return Results.Problem(title: result.Error.Code, detail: result.Error.Message, statusCode: status);
        }).WithName("AcceptProposal").Produces<AcceptProposalResponse>();

        return group;
    }
}
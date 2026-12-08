using FluentValidation;
using Microsoft.EntityFrameworkCore;
using NetTopologySuite;
using TecniGo.Api.Common.Persistence;
using TecniGo.Api.Contracts;
using TecniGo.Api.Domain.Entities;
using TecniGo.Api.Domain.Enums;

namespace TecniGo.Api.Features.Requests;

public sealed class CreateServiceRequestValidator : AbstractValidator<CreateServiceRequestRequest>
{
    public CreateServiceRequestValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().Must(x => !string.IsNullOrWhiteSpace(x)).MinimumLength(5).MaximumLength(120);
        RuleFor(x => x.Description).NotEmpty().Must(x => !string.IsNullOrWhiteSpace(x)).MinimumLength(10).MaximumLength(4000);
        RuleFor(x => x.Address).NotEmpty().Must(x => !string.IsNullOrWhiteSpace(x)).MinimumLength(5).MaximumLength(300);
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).Must(double.IsFinite);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).Must(double.IsFinite);
        RuleFor(x => x.EstimatedBudget).GreaterThan(0).LessThanOrEqualTo(9999999999.99m).When(x => x.EstimatedBudget.HasValue);
        RuleFor(x => x.ScheduledAt).Must(x => !x.HasValue || x.Value > DateTimeOffset.UtcNow)
            .WithMessage("ScheduledAt must be in the future.");
    }
}

public sealed class CreateServiceRequestHandler(AppDbContext db, IValidator<CreateServiceRequestRequest> validator)
{
    public async Task<Result<CreateServiceRequestResponse>> HandleAsync(CreateServiceRequestRequest command, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(command, ct);
        if (!validation.IsValid)
            return Result<CreateServiceRequestResponse>.Failure("validation_failed", string.Join(" ", validation.Errors.Select(x => x.ErrorMessage)));

        var clientIsValid = await db.Users.AnyAsync(x => x.Id == command.ClientId && x.Role == UserRole.Client, ct);
        if (!clientIsValid)
            return Result<CreateServiceRequestResponse>.Failure("client_not_found", "The client account was not found.");

        var categoryExists = await db.ServiceCategories.AnyAsync(x => x.Id == command.CategoryId, ct);
        if (!categoryExists)
            return Result<CreateServiceRequestResponse>.Failure("category_not_found", "The service category was not found.");

        var geometryFactory = NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);
        var entity = new ServiceRequest
        {
            Id = Guid.NewGuid(),
            ClientId = command.ClientId,
            CategoryId = command.CategoryId,
            Title = command.Title.Trim(),
            Description = command.Description.Trim(),
            Address = command.Address.Trim(),
            Location = geometryFactory.CreatePoint(new NetTopologySuite.Geometries.Coordinate(command.Longitude, command.Latitude)),
            ScheduledAt = command.ScheduledAt?.ToUniversalTime(),
            EstimatedBudget = command.EstimatedBudget,
            Status = RequestStatus.Requested,
            CreatedAt = DateTimeOffset.UtcNow
        };

        db.ServiceRequests.Add(entity);
        await db.SaveChangesAsync(ct);
        return Result<CreateServiceRequestResponse>.Success(new(entity.Id, entity.Status, entity.CreatedAt));
    }
}

public static class CreateRequestEndpoint
{
    public static RouteGroupBuilder MapCreateServiceRequest(this RouteGroupBuilder group)
    {
        group.MapPost("/", async (CreateServiceRequestRequest request, CreateServiceRequestHandler handler, CancellationToken ct) =>
        {
            var result = await handler.HandleAsync(request, ct);
            if (result.IsSuccess)
                return Results.Created($"/api/requests/{result.Value!.RequestId}", result.Value);

            var status = result.Error!.Code == "validation_failed" ? StatusCodes.Status422UnprocessableEntity : StatusCodes.Status404NotFound;
            return Results.Problem(title: result.Error.Code, detail: result.Error.Message, statusCode: status);
        }).WithName("CreateServiceRequest").WithSummary("Create a service request").Produces<CreateServiceRequestResponse>(StatusCodes.Status201Created);

        return group;
    }
}

public static class RequestFeatureExtensions
{
    public static IServiceCollection AddRequestFeatures(this IServiceCollection services)
    {
        services.AddScoped<CreateServiceRequestHandler>();
        services.AddScoped<IValidator<CreateServiceRequestRequest>, CreateServiceRequestValidator>();
        services.AddScoped<GetNearbyRequestsHandler>();
        services.AddScoped<IValidator<GetNearbyRequestsQuery>, GetNearbyRequestsValidator>();
        return services;
    }

    public static IEndpointRouteBuilder MapRequestEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGroup("/api/requests").MapCreateServiceRequest();
        endpoints.MapGroup("/api/technicians/requests").MapGetNearbyRequests();
        return endpoints;
    }
}
namespace TecniGo.Api.Common.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseTecniGoApplication(this WebApplication app)
    {
        app.UseExceptionHandler();
        app.UseStatusCodePages();
        if (app.Environment.IsDevelopment())
            app.MapOpenApi();

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapTecniGoEndpoints();
        return app;
    }
}

namespace TecniGo.Api.Common.Extensions;

public static class ApplicationBuilderExtensions
{
    public static WebApplication UseTecniGoApplication(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
            app.MapOpenApi();

        app.MapTecniGoEndpoints();
        return app;
    }
}

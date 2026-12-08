using TecniGo.Api.Common.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddOpenApi();
builder.Services.AddTecniGoServices(builder.Configuration);

var app = builder.Build();
app.UseTecniGoApplication();
app.Run();

public partial class Program { }

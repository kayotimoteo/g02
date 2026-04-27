using DebitosTributarios.Api.Endpoints;
using DebitosTributarios.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

var sqliteConnectionString = builder.Configuration.GetConnectionString("Sqlite")
    ?? throw new InvalidOperationException("Connection string 'Sqlite' nao foi configurada.");

builder.Services.AddSqliteInfrastructure(sqliteConnectionString, builder.Environment.ContentRootPath);
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options =>
{
    options.RoutePrefix = "swagger";
    options.SwaggerEndpoint("/openapi/v1.json", "Debitos Tributarios API v1");
    options.DocumentTitle = "Debitos Tributarios API";
});

await app.Services.InicializarPersistenciaAsync();

app.MapTributarioEndpoints();

app.Run();

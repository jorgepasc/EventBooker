using Npgsql;
using ReservaPlazas.Api.Health;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("reservaplazas")
    ?? throw new InvalidOperationException(
        "Falta la cadena de conexión 'reservaplazas' (ConnectionStrings:reservaplazas).");

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(connectionString));
builder.Services.AddHealthChecks().AddCheck<PostgresHealthCheck>("postgres");

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapHealthChecks("/health");

app.Run();

// Necesario para usar WebApplicationFactory<Program> desde los tests de integración.
public partial class Program;

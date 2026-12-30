using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

namespace ReservaPlazas.IntegrationTests;

public sealed class HealthEndpointTests : IAsyncLifetime
{
    // Misma versión de PostgreSQL que usa Aspire por defecto en el AppHost.
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:18.3").Build();
    private readonly ApiFactory _api;

    public HealthEndpointTests() => _api = new ApiFactory(_postgres);

    public ValueTask InitializeAsync() => new(_postgres.StartAsync(TestContext.Current.CancellationToken));

    public async ValueTask DisposeAsync()
    {
        await _api.DisposeAsync();
        await _postgres.DisposeAsync();
    }

    [Fact]
    public async Task Health_ConPostgreSqlDisponible_Responde200Healthy()
    {
        using var client = _api.CreateClient();

        using var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Health_ConPostgreSqlCaido_Responde503Unhealthy()
    {
        // El host se crea antes de parar el contenedor: con el contenedor parado ya no se puede obtener su cadena de conexión.
        using var client = _api.CreateClient();
        await _postgres.StopAsync(TestContext.Current.CancellationToken);

        using var response = await client.GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    private sealed class ApiFactory(PostgreSqlContainer postgres) : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder) =>
            builder.UseSetting("ConnectionStrings:reservaplazas", postgres.GetConnectionString());
    }
}

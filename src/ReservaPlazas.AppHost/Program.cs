var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("reservaplazas");

builder.AddDotnetProject("api", "../ReservaPlazas.Api/ReservaPlazas.Api.csproj")
    .WithReference(postgres)
    .WaitFor(postgres);

builder.Build().Run();

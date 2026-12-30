var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .AddDatabase("reservaplazas");

builder.AddDotnetProject("api", "../ReservaPlazas.Api/ReservaPlazas.Api.csproj")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithUrls(context =>
    {
        // Añade un enlace /scalar por cada endpoint de la API en el dashboard de Aspire.
        foreach (var url in context.Urls.ToList())
        {
            context.Urls.Add(new ResourceUrlAnnotation
            {
                Url = $"{url.Url.TrimEnd('/')}/scalar",
                DisplayText = "Scalar"
            });
        }
    });

builder.Build().Run();

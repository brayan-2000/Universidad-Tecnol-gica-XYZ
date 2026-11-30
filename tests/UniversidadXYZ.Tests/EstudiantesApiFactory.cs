using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace UniversidadXYZ.Tests;

public sealed class EstudiantesApiFactory : WebApplicationFactory<UniversidadXYZ.Estudiantes.ApiAssemblyMarker>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TestDatabaseName"] = $"EstudiantesTests_{Guid.NewGuid():N}"
            });
        });
    }
}

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace UniversidadXYZ.Tests;

public sealed class CursosApiFactory : WebApplicationFactory<UniversidadXYZ.Cursos.ApiAssemblyMarker>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["TestDatabaseName"] = $"CursosTests_{Guid.NewGuid():N}"
            });
        });
    }
}

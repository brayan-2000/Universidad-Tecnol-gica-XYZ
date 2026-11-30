using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Estudiantes.Data;

namespace UniversidadXYZ.Estudiantes;

public sealed class ApiAssemblyMarker;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();

        if (builder.Environment.IsEnvironment("Testing"))
        {
            var databaseName = builder.Configuration["TestDatabaseName"] ?? "EstudiantesTests";
            builder.Services.AddDbContext<EstudiantesDbContext>(
                options => options.UseInMemoryDatabase(databaseName));
        }
        else
        {
            var connectionString = builder.Configuration.GetConnectionString("Estudiantes")
                ?? throw new InvalidOperationException("Falta ConnectionStrings:Estudiantes.");
            builder.Services.AddDbContext<EstudiantesDbContext>(
                options => options.UseSqlServer(
                    connectionString,
                    sqlServer => sqlServer.EnableRetryOnFailure()));
        }

        var app = builder.Build();
        app.UseDefaultFiles();
        app.UseStaticFiles();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<EstudiantesDbContext>();
            await db.Database.EnsureCreatedAsync();
        }

        app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
        app.MapControllers();
        await app.RunAsync();
    }
}

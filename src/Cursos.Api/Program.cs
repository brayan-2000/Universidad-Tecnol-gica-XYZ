using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Cursos.Data;

namespace UniversidadXYZ.Cursos;

public sealed class ApiAssemblyMarker;

public static class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddControllers();

        if (builder.Environment.IsEnvironment("Testing"))
        {
            var databaseName = builder.Configuration["TestDatabaseName"] ?? "CursosTests";
            builder.Services.AddDbContext<CursosDbContext>(
                options => options.UseInMemoryDatabase(databaseName));
        }
        else
        {
            var connectionString = builder.Configuration.GetConnectionString("Cursos")
                ?? throw new InvalidOperationException("Falta ConnectionStrings:Cursos.");
            builder.Services.AddDbContext<CursosDbContext>(
                options => options.UseSqlServer(
                    connectionString,
                    sqlServer => sqlServer.EnableRetryOnFailure()));
        }

        var app = builder.Build();
        app.UseDefaultFiles();
        app.UseStaticFiles();

        await using (var scope = app.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<CursosDbContext>();
            await db.Database.EnsureCreatedAsync();
        }

        app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
        app.MapControllers();
        await app.RunAsync();
    }
}

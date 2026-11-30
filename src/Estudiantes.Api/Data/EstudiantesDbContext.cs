using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Estudiantes.Models;

namespace UniversidadXYZ.Estudiantes.Data;

public sealed class EstudiantesDbContext(DbContextOptions<EstudiantesDbContext> options)
    : DbContext(options)
{
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.ToTable("Estudiantes");
            entity.HasKey(estudiante => estudiante.Id);
            entity.Property(estudiante => estudiante.Codigo).HasMaxLength(30).IsRequired();
            entity.Property(estudiante => estudiante.Nombres).HasMaxLength(100).IsRequired();
            entity.Property(estudiante => estudiante.Apellidos).HasMaxLength(100).IsRequired();
            entity.Property(estudiante => estudiante.Correo).HasMaxLength(254).IsRequired();
            entity.Property(estudiante => estudiante.Carrera).HasMaxLength(120).IsRequired();
            entity.HasIndex(estudiante => estudiante.Codigo).IsUnique();
            entity.HasIndex(estudiante => estudiante.Correo).IsUnique();
        });
    }
}

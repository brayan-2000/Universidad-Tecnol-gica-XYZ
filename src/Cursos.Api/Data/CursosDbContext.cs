using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Cursos.Models;

namespace UniversidadXYZ.Cursos.Data;

public sealed class CursosDbContext(DbContextOptions<CursosDbContext> options)
    : DbContext(options)
{
    public DbSet<Curso> Cursos => Set<Curso>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curso>(entity =>
        {
            entity.ToTable("Cursos");
            entity.HasKey(curso => curso.Id);
            entity.Property(curso => curso.Codigo).HasMaxLength(30).IsRequired();
            entity.Property(curso => curso.Nombre).HasMaxLength(120).IsRequired();
            entity.Property(curso => curso.Docente).HasMaxLength(120).IsRequired();
            entity.HasIndex(curso => curso.Codigo).IsUnique();
            entity.ToTable(table => table.HasCheckConstraint(
                "CK_Cursos_Creditos", "[Creditos] BETWEEN 1 AND 30"));
        });
    }
}

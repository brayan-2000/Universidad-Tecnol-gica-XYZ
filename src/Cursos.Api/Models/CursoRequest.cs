using System.ComponentModel.DataAnnotations;

namespace UniversidadXYZ.Cursos.Models;

public sealed class CursoRequest
{
    [Required, StringLength(30)]
    public string Codigo { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string Nombre { get; init; } = string.Empty;

    [Range(1, 30)]
    public int Creditos { get; init; }

    [Required, StringLength(120)]
    public string Docente { get; init; } = string.Empty;
}

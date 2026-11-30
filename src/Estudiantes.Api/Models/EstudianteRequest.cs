using System.ComponentModel.DataAnnotations;

namespace UniversidadXYZ.Estudiantes.Models;

public sealed class EstudianteRequest
{
    [Required, StringLength(30)]
    public string Codigo { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Nombres { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Apellidos { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(254)]
    public string Correo { get; init; } = string.Empty;

    [Required, StringLength(120)]
    public string Carrera { get; init; } = string.Empty;
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Estudiantes.Data;
using UniversidadXYZ.Estudiantes.Models;

namespace UniversidadXYZ.Estudiantes.Controllers;

[ApiController]
[Route("api/estudiantes")]
public sealed class EstudiantesController(EstudiantesDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Estudiante>>> GetAll(CancellationToken cancellationToken) =>
        await db.Estudiantes.OrderBy(estudiante => estudiante.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<Estudiante>> GetById(int id, CancellationToken cancellationToken)
    {
        var estudiante = await db.Estudiantes.FirstOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        return estudiante is null ? NotFound() : Ok(estudiante);
    }

    [HttpPost]
    public async Task<ActionResult<Estudiante>> Create(
        EstudianteRequest request, CancellationToken cancellationToken)
    {
        var codigo = request.Codigo.Trim();
        var correo = request.Correo.Trim();
        if (await HasDuplicate(codigo, correo, null, cancellationToken))
        {
            return Conflict(new { error = "El código o correo ya está registrado." });
        }

        var estudiante = new Estudiante
        {
            Codigo = codigo,
            Nombres = request.Nombres.Trim(),
            Apellidos = request.Apellidos.Trim(),
            Correo = correo,
            Carrera = request.Carrera.Trim()
        };
        db.Estudiantes.Add(estudiante);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return Conflict(new { error = "El código o correo ya está registrado." });
        }

        return CreatedAtAction(nameof(GetById), new { id = estudiante.Id }, estudiante);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<ActionResult<Estudiante>> Update(
        int id, EstudianteRequest request, CancellationToken cancellationToken)
    {
        var estudiante = await db.Estudiantes.FirstOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        if (estudiante is null) return NotFound();
        var codigo = request.Codigo.Trim();
        var correo = request.Correo.Trim();
        if (await HasDuplicate(codigo, correo, id, cancellationToken))
        {
            return Conflict(new { error = "El código o correo ya está registrado." });
        }

        estudiante.Codigo = codigo;
        estudiante.Nombres = request.Nombres.Trim();
        estudiante.Apellidos = request.Apellidos.Trim();
        estudiante.Correo = correo;
        estudiante.Carrera = request.Carrera.Trim();
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return Conflict(new { error = "El código o correo ya está registrado." });
        }

        return Ok(estudiante);
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var estudiante = await db.Estudiantes.FirstOrDefaultAsync(
            item => item.Id == id, cancellationToken);
        if (estudiante is null) return NotFound();

        db.Estudiantes.Remove(estudiante);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Task<bool> HasDuplicate(
        string codigo, string correo, int? exceptId, CancellationToken cancellationToken) =>
        db.Estudiantes.AnyAsync(
            estudiante =>
                (estudiante.Codigo == codigo || estudiante.Correo == correo) &&
                (!exceptId.HasValue || estudiante.Id != exceptId.Value),
            cancellationToken);

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };
}

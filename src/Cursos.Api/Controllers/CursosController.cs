using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using UniversidadXYZ.Cursos.Data;
using UniversidadXYZ.Cursos.Models;

namespace UniversidadXYZ.Cursos.Controllers;

[ApiController]
[Route("api/cursos")]
public sealed class CursosController(CursosDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Curso>>> GetAll(CancellationToken cancellationToken) =>
        await db.Cursos.OrderBy(curso => curso.Id).ToListAsync(cancellationToken);

    [HttpGet("{id:int:min(1)}")]
    public async Task<ActionResult<Curso>> GetById(int id, CancellationToken cancellationToken)
    {
        var curso = await db.Cursos.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        return curso is null ? NotFound() : Ok(curso);
    }

    [HttpPost]
    public async Task<ActionResult<Curso>> Create(
        CursoRequest request, CancellationToken cancellationToken)
    {
        var codigo = request.Codigo.Trim();
        if (await HasDuplicate(codigo, null, cancellationToken))
        {
            return Conflict(new { error = "Ya existe un curso con ese código." });
        }

        var curso = new Curso
        {
            Codigo = codigo,
            Nombre = request.Nombre.Trim(),
            Creditos = request.Creditos,
            Docente = request.Docente.Trim()
        };
        db.Cursos.Add(curso);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return Conflict(new { error = "Ya existe un curso con ese código." });
        }

        return CreatedAtAction(nameof(GetById), new { id = curso.Id }, curso);
    }

    [HttpPut("{id:int:min(1)}")]
    public async Task<ActionResult<Curso>> Update(
        int id, CursoRequest request, CancellationToken cancellationToken)
    {
        var curso = await db.Cursos.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (curso is null) return NotFound();
        var codigo = request.Codigo.Trim();
        if (await HasDuplicate(codigo, id, cancellationToken))
        {
            return Conflict(new { error = "Ya existe un curso con ese código." });
        }

        curso.Codigo = codigo;
        curso.Nombre = request.Nombre.Trim();
        curso.Creditos = request.Creditos;
        curso.Docente = request.Docente.Trim();
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (IsUniqueViolation(exception))
        {
            return Conflict(new { error = "Ya existe un curso con ese código." });
        }

        return Ok(curso);
    }

    [HttpDelete("{id:int:min(1)}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var curso = await db.Cursos.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (curso is null) return NotFound();

        db.Cursos.Remove(curso);
        await db.SaveChangesAsync(cancellationToken);
        return NoContent();
    }

    private Task<bool> HasDuplicate(
        string codigo, int? exceptId, CancellationToken cancellationToken) =>
        db.Cursos.AnyAsync(
            curso => curso.Codigo == codigo &&
                     (!exceptId.HasValue || curso.Id != exceptId.Value),
            cancellationToken);

    private static bool IsUniqueViolation(DbUpdateException exception) =>
        exception.InnerException is SqlException { Number: 2601 or 2627 };
}

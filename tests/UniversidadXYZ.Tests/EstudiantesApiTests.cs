using System.Net;
using System.Net.Http.Json;
using UniversidadXYZ.Estudiantes.Models;

namespace UniversidadXYZ.Tests;

public sealed class EstudiantesApiTests(EstudiantesApiFactory factory)
    : IClassFixture<EstudiantesApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Serves_the_student_management_page()
    {
        var response = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Gestión de estudiantes", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Crud_endpoints_manage_students()
    {
        var student = new EstudianteRequest
        {
            Codigo = "EST-001",
            Nombres = "Ana",
            Apellidos = "Pérez",
            Correo = "ana@example.edu",
            Carrera = "Ingeniería de Sistemas"
        };

        var created = await _client.PostAsJsonAsync("/api/estudiantes", student);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var savedStudent = await created.Content.ReadFromJsonAsync<Estudiante>();
        Assert.NotNull(savedStudent);

        var fetched = await _client.GetAsync($"/api/estudiantes/{savedStudent.Id}");
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);

        student = new EstudianteRequest
        {
            Codigo = student.Codigo,
            Nombres = "Ana María",
            Apellidos = student.Apellidos,
            Correo = student.Correo,
            Carrera = student.Carrera
        };
        var updated = await _client.PutAsJsonAsync($"/api/estudiantes/{savedStudent.Id}", student);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);

        var list = await _client.GetFromJsonAsync<List<Estudiante>>("/api/estudiantes");
        Assert.Contains(list!, item => item.Nombres == "Ana María");

        var deleted = await _client.DeleteAsync($"/api/estudiantes/{savedStudent.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.GetAsync($"/api/estudiantes/{savedStudent.Id}")).StatusCode);
    }

    [Fact]
    public async Task Rejects_invalid_email_and_duplicate_codes()
    {
        var invalid = new EstudianteRequest
        {
            Codigo = "EST-INVALID",
            Nombres = "Ana",
            Apellidos = "Pérez",
            Correo = "invalid-email",
            Carrera = "Sistemas"
        };
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/api/estudiantes", invalid)).StatusCode);

        var valid = new EstudianteRequest
        {
            Codigo = "EST-DUPLICATE",
            Nombres = "Ana",
            Apellidos = "Pérez",
            Correo = "duplicate@example.edu",
            Carrera = "Sistemas"
        };
        Assert.Equal(HttpStatusCode.Created,
            (await _client.PostAsJsonAsync("/api/estudiantes", valid)).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,
            (await _client.PostAsJsonAsync("/api/estudiantes", valid)).StatusCode);
    }
}

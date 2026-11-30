using System.Net;
using System.Net.Http.Json;
using UniversidadXYZ.Cursos.Models;

namespace UniversidadXYZ.Tests;

public sealed class CursosApiTests(CursosApiFactory factory)
    : IClassFixture<CursosApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Serves_the_course_management_page()
    {
        var response = await _client.GetAsync("/");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Gestión de cursos", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Crud_endpoints_manage_courses()
    {
        var course = new CursoRequest
        {
            Codigo = "CUR-001",
            Nombre = "Bases de datos",
            Creditos = 4,
            Docente = "Luis Gómez"
        };
        var created = await _client.PostAsJsonAsync("/api/cursos", course);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var savedCourse = await created.Content.ReadFromJsonAsync<Curso>();
        Assert.NotNull(savedCourse);

        Assert.Equal(HttpStatusCode.OK,
            (await _client.GetAsync($"/api/cursos/{savedCourse.Id}")).StatusCode);

        course = new CursoRequest
        {
            Codigo = course.Codigo,
            Nombre = "Bases de datos II",
            Creditos = 5,
            Docente = course.Docente
        };
        Assert.Equal(HttpStatusCode.OK,
            (await _client.PutAsJsonAsync($"/api/cursos/{savedCourse.Id}", course)).StatusCode);

        var list = await _client.GetFromJsonAsync<List<Curso>>("/api/cursos");
        Assert.Contains(list!, item => item.Nombre == "Bases de datos II");

        Assert.Equal(HttpStatusCode.NoContent,
            (await _client.DeleteAsync($"/api/cursos/{savedCourse.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,
            (await _client.GetAsync($"/api/cursos/{savedCourse.Id}")).StatusCode);
    }

    [Fact]
    public async Task Rejects_credit_values_outside_the_allowed_range()
    {
        var course = new CursoRequest
        {
            Codigo = "CUR-INVALID",
            Nombre = "Curso",
            Creditos = 0,
            Docente = "Docente"
        };
        Assert.Equal(HttpStatusCode.BadRequest,
            (await _client.PostAsJsonAsync("/api/cursos", course)).StatusCode);
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Data;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Controllers;

[Authorize(Roles = "Estudiante")]
public class CatalogoController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _usuarios;

    public CatalogoController(ApplicationDbContext db, UserManager<IdentityUser> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }

    private async Task<CatalogoViewModel?> ConstruirModeloAsync(string? buscar, int? creditos)
    {
        var usuarioId = _usuarios.GetUserId(User);
        var estudiante = await _db.Estudiantes.Include(e => e.Carrera)
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId);
        if (estudiante == null) return null;

        var periodo = await _db.Periodos.FirstOrDefaultAsync(p => p.Abierto);
        var periodoId = periodo?.Id ?? 0;

        var consulta = _db.Cursos.Include(c => c.Docente).Include(c => c.Aula)
            .Where(c => c.CarreraId == estudiante.CarreraId);
        if (!string.IsNullOrWhiteSpace(buscar))
            consulta = consulta.Where(c => c.Codigo.Contains(buscar) || c.Nombre.Contains(buscar));
        if (creditos.HasValue)
            consulta = consulta.Where(c => c.Creditos == creditos);
        var cursos = await consulta.OrderBy(c => c.Codigo).ToListAsync();

        var ocupados = await _db.Matriculas
            .Where(m => m.PeriodoAcademicoId == periodoId)
            .GroupBy(m => m.CursoId)
            .Select(g => new { CursoId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.CursoId, x => x.Total);

        var misCursos = await _db.Matriculas
            .Where(m => m.EstudianteId == estudiante.Id && m.PeriodoAcademicoId == periodoId)
            .Select(m => m.CursoId).ToListAsync();

        var modelo = new CatalogoViewModel
        {
            Estudiante = estudiante,
            Periodo = periodo,
            Buscar = buscar,
            Creditos = creditos
        };
        foreach (var curso in cursos)
        {
            ocupados.TryGetValue(curso.Id, out var usados);
            modelo.Items.Add(new CursoCatalogoItem
            {
                Curso = curso,
                CuposDisponibles = curso.CupoMaximo - usados,
                Matriculado = misCursos.Contains(curso.Id)
            });
        }
        return modelo;
    }

    public async Task<IActionResult> Index(string? buscar, int? creditos)
    {
        var modelo = await ConstruirModeloAsync(buscar, creditos);
        if (modelo == null) return RedirectToAction("AccesoDenegado", "Cuenta");
        return View(modelo);
    }

    // Devuelve solo la tabla; se usa con AJAX para filtrar sin recargar la página
    public async Task<IActionResult> Tabla(string? buscar, int? creditos)
    {
        var modelo = await ConstruirModeloAsync(buscar, creditos);
        if (modelo == null) return Unauthorized();
        return PartialView("_TablaCursos", modelo);
    }
}

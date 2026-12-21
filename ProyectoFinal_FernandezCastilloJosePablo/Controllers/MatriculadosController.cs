using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Data;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Controllers;

[Authorize(Roles = "Administrador")]
public class MatriculadosController : Controller
{
    private readonly ApplicationDbContext _db;

    public MatriculadosController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index(int? cursoId, int? periodoId)
    {
        var periodos = await _db.Periodos.OrderByDescending(p => p.FechaInicio).ToListAsync();
        var seleccionado = periodoId ?? periodos.FirstOrDefault(p => p.Abierto)?.Id ?? periodos.FirstOrDefault()?.Id;

        ViewBag.Periodos = new SelectList(periodos, "Id", "Nombre", seleccionado);
        ViewBag.Cursos = new SelectList(await _db.Cursos.OrderBy(c => c.Codigo)
            .Select(c => new { c.Id, Texto = c.Codigo + " - " + c.Nombre }).ToListAsync(), "Id", "Texto", cursoId);

        var lista = new List<Matricula>();
        if (cursoId.HasValue && seleccionado.HasValue)
        {
            lista = await _db.Matriculas
                .Include(m => m.Estudiante).Include(m => m.Nota)
                .Where(m => m.CursoId == cursoId && m.PeriodoAcademicoId == seleccionado)
                .OrderBy(m => m.Estudiante!.NombreCompleto)
                .ToListAsync();

            var curso = await _db.Cursos.FindAsync(cursoId);
            ViewBag.CupoMaximo = curso?.CupoMaximo ?? 0;
        }
        ViewBag.CursoSeleccionado = cursoId;
        return View(lista);
    }

    // Solicitud AJAX: guarda la nota de una matrícula
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> GuardarNota(int matriculaId, decimal valor)
    {
        if (valor < 0 || valor > 100)
            return Json(new { ok = false, mensaje = "La nota debe estar entre 0 y 100." });

        var matricula = await _db.Matriculas.Include(m => m.Nota).FirstOrDefaultAsync(m => m.Id == matriculaId);
        if (matricula == null)
            return Json(new { ok = false, mensaje = "No se encontró la matrícula." });

        if (matricula.Nota == null)
            _db.Notas.Add(new Nota { MatriculaId = matriculaId, Valor = valor });
        else
        {
            matricula.Nota.Valor = valor;
            matricula.Nota.Fecha = DateTime.Now;
        }
        await _db.SaveChangesAsync();
        return Json(new { ok = true, mensaje = "La nota se guardó correctamente." });
    }
}

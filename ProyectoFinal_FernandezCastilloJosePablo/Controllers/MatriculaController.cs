using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Data;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Controllers;

[Authorize(Roles = "Estudiante")]
public class MatriculaController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<IdentityUser> _usuarios;

    public MatriculaController(ApplicationDbContext db, UserManager<IdentityUser> usuarios)
    {
        _db = db;
        _usuarios = usuarios;
    }

    private async Task<Estudiante?> ObtenerEstudianteAsync()
    {
        var usuarioId = _usuarios.GetUserId(User);
        return await _db.Estudiantes.Include(e => e.Carrera)
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId);
    }

    private async Task<MiMatriculaViewModel?> ConstruirModeloAsync()
    {
        var estudiante = await ObtenerEstudianteAsync();
        if (estudiante == null) return null;

        var periodo = await _db.Periodos.FirstOrDefaultAsync(p => p.Abierto);
        var periodoId = periodo?.Id ?? 0;

        var matriculas = await _db.Matriculas
            .Include(m => m.Curso).ThenInclude(c => c!.Docente)
            .Include(m => m.Curso).ThenInclude(c => c!.Aula)
            .Where(m => m.EstudianteId == estudiante.Id && m.PeriodoAcademicoId == periodoId)
            .OrderBy(m => m.Curso!.Codigo)
            .ToListAsync();

        return new MiMatriculaViewModel { Estudiante = estudiante, Periodo = periodo, Matriculas = matriculas };
    }

    public async Task<IActionResult> Index()
    {
        var modelo = await ConstruirModeloAsync();
        if (modelo == null) return RedirectToAction("AccesoDenegado", "Cuenta");
        return View(modelo);
    }

    public async Task<IActionResult> Comprobante()
    {
        var modelo = await ConstruirModeloAsync();
        if (modelo == null) return RedirectToAction("AccesoDenegado", "Cuenta");
        return View(modelo);
    }

    public async Task<IActionResult> Notas()
    {
        var estudiante = await ObtenerEstudianteAsync();
        if (estudiante == null) return RedirectToAction("AccesoDenegado", "Cuenta");

        var matriculas = await _db.Matriculas
            .Include(m => m.Curso).Include(m => m.PeriodoAcademico).Include(m => m.Nota)
            .Where(m => m.EstudianteId == estudiante.Id)
            .OrderByDescending(m => m.Id)
            .ToListAsync();
        return View(matriculas);
    }

    private async Task<int> TotalCreditosAsync(int estudianteId, int periodoId)
    {
        return await _db.Matriculas
            .Where(m => m.EstudianteId == estudianteId && m.PeriodoAcademicoId == periodoId)
            .SumAsync(m => m.Curso!.Creditos);
    }

    // Solicitud AJAX: matricula un curso
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Matricular(int cursoId)
    {
        var estudiante = await ObtenerEstudianteAsync();
        if (estudiante == null) return Json(new { ok = false, mensaje = "No se encontró tu perfil de estudiante." });

        var periodo = await _db.Periodos.FirstOrDefaultAsync(p => p.Abierto);
        if (periodo == null) return Json(new { ok = false, mensaje = "La matrícula está cerrada en este momento." });

        var curso = await _db.Cursos
            .FirstOrDefaultAsync(c => c.Id == cursoId && c.CarreraId == estudiante.CarreraId);
        if (curso == null) return Json(new { ok = false, mensaje = "El curso no pertenece a tu carrera." });

        if (await _db.Matriculas.AnyAsync(m => m.EstudianteId == estudiante.Id && m.CursoId == cursoId && m.PeriodoAcademicoId == periodo.Id))
            return Json(new { ok = false, mensaje = "Ya estás matriculado en este curso." });

        var usados = await _db.Matriculas.CountAsync(m => m.CursoId == cursoId && m.PeriodoAcademicoId == periodo.Id);
        if (usados >= curso.CupoMaximo)
            return Json(new { ok = false, mensaje = "El curso no tiene cupos disponibles." });

        var choque = await _db.Matriculas
            .Where(m => m.EstudianteId == estudiante.Id && m.PeriodoAcademicoId == periodo.Id && m.Curso!.Horario == curso.Horario)
            .Select(m => m.Curso!.Nombre)
            .FirstOrDefaultAsync();
        if (choque != null)
            return Json(new { ok = false, mensaje = $"Choque de horario con el curso {choque} ({curso.Horario})." });

        _db.Matriculas.Add(new Matricula { EstudianteId = estudiante.Id, CursoId = cursoId, PeriodoAcademicoId = periodo.Id });
        await _db.SaveChangesAsync();

        var total = await TotalCreditosAsync(estudiante.Id, periodo.Id);
        return Json(new { ok = true, mensaje = $"Te matriculaste en {curso.Nombre}.", totalCreditos = total });
    }

    // Solicitud AJAX: retira un curso
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Retirar(int cursoId)
    {
        var estudiante = await ObtenerEstudianteAsync();
        if (estudiante == null) return Json(new { ok = false, mensaje = "No se encontró tu perfil de estudiante." });

        var periodo = await _db.Periodos.FirstOrDefaultAsync(p => p.Abierto);
        if (periodo == null) return Json(new { ok = false, mensaje = "La matrícula está cerrada: no se pueden retirar cursos." });

        var matricula = await _db.Matriculas.Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.EstudianteId == estudiante.Id && m.CursoId == cursoId && m.PeriodoAcademicoId == periodo.Id);
        if (matricula == null) return Json(new { ok = false, mensaje = "No estás matriculado en ese curso." });

        var nombre = matricula.Curso?.Nombre;
        _db.Matriculas.Remove(matricula);
        await _db.SaveChangesAsync();

        var total = await TotalCreditosAsync(estudiante.Id, periodo.Id);
        return Json(new { ok = true, mensaje = $"Retiraste el curso {nombre}.", totalCreditos = total });
    }
}

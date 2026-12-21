using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Data;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Controllers;

[Authorize(Roles = "Administrador")]
public class AulasController : Controller
{
    private readonly ApplicationDbContext _db;

    public AulasController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Aulas.Include(a => a.Cursos).OrderBy(a => a.Codigo).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(Aula aula)
    {
        if (!ModelState.IsValid)
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
        else if (await _db.Aulas.AnyAsync(a => a.Codigo == aula.Codigo))
            TempData["Error"] = "Ya existe un aula con ese código.";
        else
        {
            _db.Aulas.Add(aula);
            await _db.SaveChangesAsync();
            TempData["Exito"] = "El aula se registró correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Eliminar(int id)
    {
        var aula = await _db.Aulas.FindAsync(id);
        if (aula == null) return NotFound();

        if (await _db.Cursos.AnyAsync(c => c.AulaId == id))
            TempData["Error"] = "No se puede eliminar: el aula está asignada a cursos.";
        else
        {
            _db.Aulas.Remove(aula);
            await _db.SaveChangesAsync();
            TempData["Exito"] = "El aula se eliminó correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }
}

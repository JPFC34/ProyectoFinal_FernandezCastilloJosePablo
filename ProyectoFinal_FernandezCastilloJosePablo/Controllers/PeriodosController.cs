using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Data;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Controllers;

[Authorize(Roles = "Administrador")]
public class PeriodosController : Controller
{
    private readonly ApplicationDbContext _db;

    public PeriodosController(ApplicationDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        return View(await _db.Periodos.OrderByDescending(p => p.FechaInicio).ToListAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(PeriodoAcademico periodo)
    {
        if (string.IsNullOrWhiteSpace(periodo.Nombre))
            TempData["Error"] = "El nombre del período es obligatorio.";
        else if (periodo.FechaFin <= periodo.FechaInicio)
            TempData["Error"] = "La fecha de fin debe ser posterior a la fecha de inicio.";
        else if (await _db.Periodos.AnyAsync(p => p.Nombre == periodo.Nombre))
            TempData["Error"] = "Ya existe un período con ese nombre.";
        else
        {
            periodo.Abierto = false;
            _db.Periodos.Add(periodo);
            await _db.SaveChangesAsync();
            TempData["Exito"] = "El período se registró correctamente.";
        }
        return RedirectToAction(nameof(Index));
    }

    // Solicitud AJAX: abre o cierra la matrícula de un período (solo uno puede estar abierto)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Alternar(int id)
    {
        var periodo = await _db.Periodos.FindAsync(id);
        if (periodo == null) return Json(new { ok = false, mensaje = "No se encontró el período." });

        var abrir = !periodo.Abierto;
        if (abrir)
        {
            foreach (var otro in await _db.Periodos.Where(p => p.Abierto).ToListAsync())
                otro.Abierto = false;
        }
        periodo.Abierto = abrir;
        await _db.SaveChangesAsync();

        return Json(new
        {
            ok = true,
            abierto = abrir,
            mensaje = abrir ? $"La matrícula de {periodo.Nombre} está abierta." : $"La matrícula de {periodo.Nombre} fue cerrada."
        });
    }
}

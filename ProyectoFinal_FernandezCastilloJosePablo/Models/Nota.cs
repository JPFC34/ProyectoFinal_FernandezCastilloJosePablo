using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_FernandezCastilloJosePablo.Models;

public class Nota
{
    public int Id { get; set; }

    public int MatriculaId { get; set; }
    public Matricula? Matricula { get; set; }

    [Range(0, 100, ErrorMessage = "La nota debe estar entre 0 y 100.")]
    [Display(Name = "Nota")]
    public decimal Valor { get; set; }

    public DateTime Fecha { get; set; } = DateTime.Now;
}

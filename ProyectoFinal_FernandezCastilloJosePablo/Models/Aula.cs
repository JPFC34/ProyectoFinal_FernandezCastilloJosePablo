using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_FernandezCastilloJosePablo.Models;

public class Aula
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El código del aula es obligatorio.")]
    [StringLength(10, ErrorMessage = "El código admite máximo 10 caracteres.")]
    [Display(Name = "Código")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "El edificio es obligatorio.")]
    [StringLength(50, ErrorMessage = "El edificio admite máximo 50 caracteres.")]
    [Display(Name = "Edificio")]
    public string Edificio { get; set; } = string.Empty;

    [Range(1, 500, ErrorMessage = "La capacidad debe estar entre 1 y 500.")]
    [Display(Name = "Capacidad")]
    public int Capacidad { get; set; } = 30;

    public ICollection<Curso> Cursos { get; set; } = new List<Curso>();
}

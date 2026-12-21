using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_FernandezCastilloJosePablo.Models;

public class PeriodoAcademico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del período es obligatorio.")]
    [StringLength(30, ErrorMessage = "El nombre admite máximo 30 caracteres.")]
    [Display(Name = "Nombre del período")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Fecha de inicio")]
    [DataType(DataType.Date)]
    public DateTime FechaInicio { get; set; } = DateTime.Today;

    [Display(Name = "Fecha de fin")]
    [DataType(DataType.Date)]
    public DateTime FechaFin { get; set; } = DateTime.Today.AddMonths(4);

    [Display(Name = "Matrícula abierta")]
    public bool Abierto { get; set; }

    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}

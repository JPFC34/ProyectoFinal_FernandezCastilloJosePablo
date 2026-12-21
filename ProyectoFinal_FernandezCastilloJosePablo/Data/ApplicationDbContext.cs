using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Curso> Cursos => Set<Curso>();
    public DbSet<Docente> Docentes => Set<Docente>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();
    public DbSet<Matricula> Matriculas => Set<Matricula>();
    public DbSet<PeriodoAcademico> Periodos => Set<PeriodoAcademico>();
    public DbSet<Aula> Aulas => Set<Aula>();
    public DbSet<Nota> Notas => Set<Nota>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Carrera>().HasIndex(c => c.Codigo).IsUnique();
        builder.Entity<Curso>().HasIndex(c => c.Codigo).IsUnique();
        builder.Entity<Estudiante>().HasIndex(e => e.Cedula).IsUnique();
        builder.Entity<Aula>().HasIndex(a => a.Codigo).IsUnique();
        builder.Entity<Nota>().Property(n => n.Valor).HasPrecision(5, 2);

        builder.Entity<Curso>()
            .HasOne(c => c.Carrera).WithMany(c => c.Cursos)
            .HasForeignKey(c => c.CarreraId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Curso>()
            .HasOne(c => c.Docente).WithMany(d => d.Cursos)
            .HasForeignKey(c => c.DocenteId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Curso>()
            .HasOne(c => c.Aula).WithMany(a => a.Cursos)
            .HasForeignKey(c => c.AulaId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Estudiante>()
            .HasOne(e => e.Carrera).WithMany(c => c.Estudiantes)
            .HasForeignKey(e => e.CarreraId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matricula>()
            .HasOne(m => m.Estudiante).WithMany(e => e.Matriculas)
            .HasForeignKey(m => m.EstudianteId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matricula>()
            .HasOne(m => m.Curso).WithMany(c => c.Matriculas)
            .HasForeignKey(m => m.CursoId).OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Matricula>()
            .HasOne(m => m.PeriodoAcademico).WithMany(p => p.Matriculas)
            .HasForeignKey(m => m.PeriodoAcademicoId).OnDelete(DeleteBehavior.Restrict);

        // Un estudiante no puede matricular el mismo curso dos veces en el mismo período
        builder.Entity<Matricula>()
            .HasIndex(m => new { m.EstudianteId, m.CursoId, m.PeriodoAcademicoId }).IsUnique();

        builder.Entity<Nota>()
            .HasOne(n => n.Matricula).WithOne(m => m.Nota)
            .HasForeignKey<Nota>(n => n.MatriculaId).OnDelete(DeleteBehavior.Restrict);
    }
}

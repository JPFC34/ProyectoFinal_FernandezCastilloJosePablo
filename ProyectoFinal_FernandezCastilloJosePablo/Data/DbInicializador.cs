using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_FernandezCastilloJosePablo.Models;

namespace ProyectoFinal_FernandezCastilloJosePablo.Data;

// Crea la base de datos, los roles, el administrador inicial y datos de ejemplo
public static class DbInicializador
{
    public const string RolAdmin = "Administrador";
    public const string RolEstudiante = "Estudiante";
    public const string CorreoAdmin = "admin@uhcr.ac.cr";
    public const string ClaveAdmin = "Admin123!";

    public static async Task InicializarAsync(IServiceProvider servicios)
    {
        var db = servicios.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roles = servicios.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var rol in new[] { RolAdmin, RolEstudiante })
        {
            if (!await roles.RoleExistsAsync(rol))
                await roles.CreateAsync(new IdentityRole(rol));
        }

        var usuarios = servicios.GetRequiredService<UserManager<IdentityUser>>();
        if (await usuarios.FindByEmailAsync(CorreoAdmin) == null)
        {
            var admin = new IdentityUser { UserName = CorreoAdmin, Email = CorreoAdmin, EmailConfirmed = true };
            var resultado = await usuarios.CreateAsync(admin, ClaveAdmin);
            if (resultado.Succeeded)
                await usuarios.AddToRoleAsync(admin, RolAdmin);
        }

        if (!await db.Carreras.AnyAsync())
        {
            var sis = new Carrera { Codigo = "SIS", Nombre = "Ingeniería en Sistemas", CantidadCiclos = 8 };
            var adm = new Carrera { Codigo = "ADM", Nombre = "Administración de Empresas", CantidadCiclos = 8 };
            var der = new Carrera { Codigo = "DER", Nombre = "Derecho", CantidadCiclos = 10 };
            db.Carreras.AddRange(sis, adm, der);

            var rojas = new Docente { Nombre = "María Rojas", Correo = "mrojas@uhcr.ac.cr", Especialidad = "Programación" };
            var vega = new Docente { Nombre = "Luis Vega", Correo = "lvega@uhcr.ac.cr", Especialidad = "Bases de datos" };
            var mora = new Docente { Nombre = "Ana Mora", Correo = "amora@uhcr.ac.cr", Especialidad = "Matemática" };
            var solis = new Docente { Nombre = "Jorge Solís", Correo = "jsolis@uhcr.ac.cr", Especialidad = "Redes" };
            db.Docentes.AddRange(rojas, vega, mora, solis);

            db.Cursos.AddRange(
                new Curso { Codigo = "SIS-101", Nombre = "Programación Orientada a Objetos", Creditos = 4, CupoMaximo = 30, Horario = "L-J 8:00", Carrera = sis, Docente = rojas },
                new Curso { Codigo = "MAT-110", Nombre = "Cálculo I", Creditos = 4, CupoMaximo = 30, Horario = "M-V 9:00", Carrera = sis, Docente = mora },
                new Curso { Codigo = "SIS-120", Nombre = "Bases de Datos", Creditos = 3, CupoMaximo = 25, Horario = "K 14:00", Carrera = sis, Docente = vega },
                new Curso { Codigo = "SIS-130", Nombre = "Redes de Computadoras", Creditos = 3, CupoMaximo = 25, Horario = "V 18:00", Carrera = sis, Docente = solis },
                new Curso { Codigo = "ADM-101", Nombre = "Contabilidad I", Creditos = 3, CupoMaximo = 30, Horario = "L-M 10:00", Carrera = adm },
                new Curso { Codigo = "ADM-110", Nombre = "Administración General", Creditos = 3, CupoMaximo = 30, Horario = "K-J 10:00", Carrera = adm },
                new Curso { Codigo = "DER-101", Nombre = "Introducción al Derecho", Creditos = 3, CupoMaximo = 35, Horario = "L-M 16:00", Carrera = der });

            await db.SaveChangesAsync();
        }

        // Cursos adicionales (solo se agregan si su código aún no existe)
        var carrerasPorCodigo = await db.Carreras.ToDictionaryAsync(c => c.Codigo);
        var docentesPorCorreo = await db.Docentes.ToDictionaryAsync(d => d.Correo);
        var extras = new (string Codigo, string Nombre, int Creditos, int Cupo, string Horario, string Carrera, string? Docente)[]
        {
            ("SIS-140", "Ingeniería de Software", 4, 30, "L-J 10:00", "SIS", "mrojas@uhcr.ac.cr"),
            ("SIS-150", "Estructuras de Datos", 4, 30, "M-V 14:00", "SIS", "lvega@uhcr.ac.cr"),
            ("MAT-120", "Álgebra Lineal", 3, 30, "K-J 8:00", "SIS", "amora@uhcr.ac.cr"),
            ("ADM-120", "Mercadeo", 3, 30, "L-M 14:00", "ADM", null),
            ("ADM-130", "Finanzas Corporativas", 4, 30, "K-J 16:00", "ADM", null),
            ("DER-110", "Derecho Civil", 4, 35, "M-V 16:00", "DER", null),
            ("DER-120", "Derecho Penal", 4, 35, "L-J 18:00", "DER", null)
        };
        foreach (var extra in extras)
        {
            if (!carrerasPorCodigo.ContainsKey(extra.Carrera)) continue;
            if (await db.Cursos.AnyAsync(c => c.Codigo == extra.Codigo)) continue;

            int? docenteId = null;
            if (extra.Docente != null && docentesPorCorreo.TryGetValue(extra.Docente, out var docente))
                docenteId = docente.Id;

            db.Cursos.Add(new Curso
            {
                Codigo = extra.Codigo,
                Nombre = extra.Nombre,
                Creditos = extra.Creditos,
                CupoMaximo = extra.Cupo,
                Horario = extra.Horario,
                CarreraId = carrerasPorCodigo[extra.Carrera].Id,
                DocenteId = docenteId
            });
        }
        await db.SaveChangesAsync();

        if (!await db.Periodos.AnyAsync())
        {
            db.Periodos.Add(new PeriodoAcademico
            {
                Nombre = "I Ciclo 2027",
                FechaInicio = new DateTime(2027, 1, 11),
                FechaFin = new DateTime(2027, 4, 30),
                Abierto = true
            });
            await db.SaveChangesAsync();
        }

        if (!await db.Aulas.AnyAsync())
        {
            var aulas = new List<Aula>
            {
                new() { Codigo = "A-101", Edificio = "Edificio Central", Capacidad = 35 },
                new() { Codigo = "A-102", Edificio = "Edificio Central", Capacidad = 35 },
                new() { Codigo = "B-201", Edificio = "Edificio de Ingeniería", Capacidad = 30 },
                new() { Codigo = "LAB-1", Edificio = "Laboratorios", Capacidad = 25 }
            };
            db.Aulas.AddRange(aulas);
            await db.SaveChangesAsync();

            var cursos = await db.Cursos.Where(c => c.AulaId == null).OrderBy(c => c.Id).ToListAsync();
            for (var i = 0; i < cursos.Count; i++)
                cursos[i].AulaId = aulas[i % aulas.Count].Id;
            await db.SaveChangesAsync();
        }
    }
}

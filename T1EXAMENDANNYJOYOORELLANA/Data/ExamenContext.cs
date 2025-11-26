using Microsoft.EntityFrameworkCore;
using T1EXAMENDANNYJOYOORELLANA.Modelos;


public class  ExamenContext : DbContext
{
    public ExamenContext(DbContextOptions<ExamenContext> options) : base(options)
    {
    }

    public DbSet<Curso> Cursos { get; set; }
    public DbSet<NivelAcademico> NivelAcademico { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NivelAcademico>()
            .HasMany(n => n.Cursos)
            .WithOne(c => c.NivelAcademico)
            .HasForeignKey(c => c.NivelAcademicoId);

        // NIVELES ACADEMICOS
        modelBuilder.Entity<NivelAcademico>().HasData(
            new NivelAcademico { NivelAcademicoId = 1, Descripcion = "Pregrado", Orden = 10 },
            new NivelAcademico { NivelAcademicoId = 2, Descripcion = "Postgrado - Maestría", Orden = 20 },
            new NivelAcademico { NivelAcademicoId = 3, Descripcion = "Educación Continua", Orden = 30 }
        );

        // --- CURSOS ---
        modelBuilder.Entity<Curso>().HasData(
            
            new Curso
            {
                CursoId = 1,
                CodigoCurso = "ING-101",
                NombreCurso = "Lógica Algorítmica",
                Creditos = 4,
                HorasSemanales = 5,
                NivelAcademicoId = 1
            },
            new Curso
            {
                CursoId = 2,
                CodigoCurso = "WEB-204",
                NombreCurso = "Desarrollo Fullstack con .NET",
                Creditos = 5,
                HorasSemanales = 8,
                NivelAcademicoId = 1
            },
            new Curso
            {
                CursoId = 3,
                CodigoCurso = "DB-300",
                NombreCurso = "Modelado de Bases de Datos NoSQL",
                Creditos = 3,
                HorasSemanales = 4,
                NivelAcademicoId = 1
            },
            new Curso
            {
                CursoId = 4,
                CodigoCurso = "UX-105",
                NombreCurso = "Diseño de Interfaces Móviles",
                Creditos = 3,
                HorasSemanales = 4,
                NivelAcademicoId = 1
            },

            // NIVEL 2: 
            new Curso
            {
                CursoId = 5,
                CodigoCurso = "MBA-800",
                NombreCurso = "Gerencia de Proyectos Ágiles (Scrum)",
                Creditos = 6,
                HorasSemanales = 4,
                NivelAcademicoId = 2
            },
            new Curso
            {
                CursoId = 6,
                CodigoCurso = "AI-900",
                NombreCurso = "Machine Learning Empresarial",
                Creditos = 5,
                HorasSemanales = 6,
                NivelAcademicoId = 2
            },
            new Curso
            {
                CursoId = 7,
                CodigoCurso = "SEC-750",
                NombreCurso = "Ciberseguridad y Hacking Ético",
                Creditos = 4,
                HorasSemanales = 5,
                NivelAcademicoId = 2
            },

            // NIVEL 3: 
            new Curso
            {
                CursoId = 8,
                CodigoCurso = "AWS-001",
                NombreCurso = "Arquitectura en la Nube (AWS)",
                Creditos = 3,
                HorasSemanales = 3,
                NivelAcademicoId = 3
            },
            new Curso
            {
                CursoId = 9,
                CodigoCurso = "QA-002",
                NombreCurso = "Automatización de Pruebas (Selenium)",
                Creditos = 2,
                HorasSemanales = 4,
                NivelAcademicoId = 3
            },
            new Curso
            {
                CursoId = 10,
                CodigoCurso = "DEV-003",
                NombreCurso = "DevOps con Docker y Kubernetes",
                Creditos = 4,
                HorasSemanales = 5,
                NivelAcademicoId = 3
            },
            new Curso
            {
                CursoId = 11,
                CodigoCurso = "MKT-004",
                NombreCurso = "Growth Hacking para Startups",
                Creditos = 2,
                HorasSemanales = 2,
                NivelAcademicoId = 3
            }
        );
    }
}
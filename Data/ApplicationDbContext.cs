using Microsoft.EntityFrameworkCore;
using DSW1_T1_YAULI_MISCO_PAUL.Models;

namespace DSW1_T1_YAULI_MISCO_PAUL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Curso> Cursos => Set<Curso>();
        public DbSet<NivelAcademico> NivelesAcademicos => Set<NivelAcademico>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NivelAcademico>()
                .HasMany(n => n.Cursos)
                .WithOne(c => c.NivelAcademico)
                .HasForeignKey(c => c.NivelAcademicoId);

            modelBuilder.Entity<NivelAcademico>().HasData(
                new NivelAcademico
                {
                    NivelAcademicoId = 1,
                    Descripcion = "Pregrado",
                    Orden = 1
                },
                new NivelAcademico
                {
                    NivelAcademicoId = 2,
                    Descripcion = "Posgrado",
                    Orden = 2
                }
            );

            modelBuilder.Entity<Curso>().HasData(
                new Curso
                {
                    CursoId = 1,
                    CodigoCurso = "CURS-001",
                    NombreCurso = "Programación I",
                    Creditos = 4,
                    HorasSemanales = 6,
                    NivelAcademicoId = 1
                },
                new Curso
                {
                    CursoId = 2,
                    CodigoCurso = "CURS-002",
                    NombreCurso = "Base de Datos",
                    Creditos = 3,
                    HorasSemanales = 4,
                    NivelAcademicoId = 1
                },
                new Curso
                {
                    CursoId = 3,
                    CodigoCurso = "CURS-101",
                    NombreCurso = "Arquitectura de Software",
                    Creditos = 4,
                    HorasSemanales = 5,
                    NivelAcademicoId = 2
                }
            );
        }
    }
}

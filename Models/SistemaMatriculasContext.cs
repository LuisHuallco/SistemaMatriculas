using Microsoft.EntityFrameworkCore;

namespace SistemaMatriculas.Models
{
    public class SistemaMatriculasContext : DbContext
    {
        public SistemaMatriculasContext(DbContextOptions<SistemaMatriculasContext> options)
            : base(options)
        {
        }

        public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Curso> Cursos { get; set; }

        public DbSet<Matricula> Matriculas { get; set; }
    }
}
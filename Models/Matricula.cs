using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaMatriculas.Models
{
    public class Matricula
    {
        [Key]
        public int IdMatricula { get; set; }

        // Fecha automática
        public DateTime Fecha { get; set; } = DateTime.Now;

        [Required]
        public string Estado { get; set; }

        // Foreign Key Estudiante
        public int IdEstudiante { get; set; }

        [ForeignKey("IdEstudiante")]
        public Estudiante? Estudiante { get; set; }

        // Foreign Key Curso
        public int IdCurso { get; set; }

        [ForeignKey("IdCurso")]
        public Curso? Curso { get; set; }
    }
}
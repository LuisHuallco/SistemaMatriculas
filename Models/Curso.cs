using System.ComponentModel.DataAnnotations;

namespace SistemaMatriculas.Models
{
    public class Curso
    {
        [Key]
        public int IdCurso { get; set; }

        [Required]
        public string NombreCurso { get; set; }

        [Required]
        public string Descripcion { get; set; }

        [Required]
        public string Horario { get; set; }

        [Required]
        public string Aula { get; set; }

        // Relación
        public ICollection<Matricula>? Matriculas { get; set; }
    }
}
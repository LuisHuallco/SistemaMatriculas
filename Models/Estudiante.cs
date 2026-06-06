using System.ComponentModel.DataAnnotations;

namespace SistemaMatriculas.Models
{
    public class Estudiante
    {
        [Key]
        public int IdEstudiante { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string Apellido { get; set; }

        [Required]
        public string Correo { get; set; }

        [Required]
        public string Telefono { get; set; }

        // Relación
        public ICollection<Matricula>? Matriculas { get; set; }
    }
}
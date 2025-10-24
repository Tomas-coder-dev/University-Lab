using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    [MetadataType(typeof(EnrollmentMetadata))]
    public partial class Enrollment
    {
        // Esta clase partial queda vacía: solo asocia los metadatos.
    }

    public class EnrollmentMetadata
    {
        // Nota: los nombres deben coincidir con las propiedades del modelo original.
        [Display(Name = "ID de Inscripción")]
        public int EnrollmentID { get; set; }

        [Display(Name = "Calificación")]
        [Range(0.0, 4.0, ErrorMessage = "La calificación debe estar entre {1} y {2}.")]
        public decimal? Grade { get; set; }

        [Display(Name = "Curso")]
        [Required(ErrorMessage = "El curso es obligatorio.")]
        public int CourseID { get; set; }

        [Display(Name = "Estudiante")]
        [Required(ErrorMessage = "El estudiante es obligatorio.")]
        public int StudentID { get; set; }

        // Si quieres controlar cómo se muestran las relaciones, puedes añadir propiedades auxiliares aquí.
    }
}
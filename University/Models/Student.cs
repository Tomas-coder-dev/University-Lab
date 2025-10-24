using System;
using System.ComponentModel.DataAnnotations;

namespace University.Models
{
    [MetadataType(typeof(StudentMetadata))]
    public partial class Student
    {
        // Partial vacío para asociar metadatos sin tocar el archivo auto-generado.
    }

    public class StudentMetadata
    {
        [Display(Name = "ID de Estudiante")]
        public int StudentID { get; set; }

        [Required(ErrorMessage = "El apellido es obligatorio.")]
        [StringLength(50, ErrorMessage = "El apellido no puede tener más de {1} caracteres.")]
        [Display(Name = "Apellido")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede tener más de {1} caracteres.")]
        [Display(Name = "Nombre")]
        public string FirstName { get; set; }

        [EmailAddress(ErrorMessage = "El correo electrónico no es válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede tener más de {1} caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Fecha de inscripción")]
        public DateTime? EnrollmentDate { get; set; }
    }
}
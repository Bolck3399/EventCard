using System;
using System.ComponentModel.DataAnnotations;
/**namespace EventEase.Models
{
    public class Evento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
        public string Localizacion { get; set; } = string.Empty;
    }
}**/


namespace EventEase.Models
{
    // Assuming EventoApp is a class that represents an event in your application
    // If this is not the case, please adjust the class definition accordingly
    public class EventoApp
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100, ErrorMessage = "El nombre es demasiado largo.")]
        public required string Nombre { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria.")]
        public DateTime Fecha { get; set; }

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(200, ErrorMessage = "La descripción es demasiado larga.")]
        public required string Descripcion { get; set; }

        [Required(ErrorMessage = "La localización es obligatoria.")]
        public required string Localizacion { get; set; }
    }
}
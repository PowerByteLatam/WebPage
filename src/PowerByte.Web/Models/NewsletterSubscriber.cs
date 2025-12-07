using System.ComponentModel.DataAnnotations;

namespace PowerByte.Web.Models
{
    public class NewsletterSubscriber
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        public string Email { get; set; } = string.Empty;
        
        public DateTime SubscribedDate { get; set; } = DateTime.Now;
        
        public bool IsActive { get; set; } = true;
        
        [StringLength(50, ErrorMessage = "La fuente no puede exceder 50 caracteres")]
        public string? Source { get; set; } // Para rastrear de dónde vino la suscripción
    }
}


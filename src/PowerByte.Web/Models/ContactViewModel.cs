using System.ComponentModel.DataAnnotations;

namespace PowerByte.Web.Models
{
    public class ContactViewModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        [MinLength(5, ErrorMessage = "El nombre debe tener al menos 5 caracteres")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es requerido")]
        [EmailAddress(ErrorMessage = "Formato de email inválido")]
        [StringLength(100, ErrorMessage = "El email no puede exceder 100 caracteres")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El WhatsApp es requerido")]
        [StringLength(20, ErrorMessage = "El WhatsApp no puede exceder 20 caracteres")]
        [RegularExpression(@"^\+?[1-9]\d{1,14}$", ErrorMessage = "Formato de WhatsApp inválido")]
        public string WhatsApp { get; set; } = string.Empty;

        [Required(ErrorMessage = "El mensaje es requerido")]
        [StringLength(1000, ErrorMessage = "El mensaje no puede exceder 1000 caracteres")]
        [MinLength(10, ErrorMessage = "El mensaje debe tener al menos 10 caracteres")]
        public string Message { get; set; } = string.Empty;

        public DateTime SentDate { get; set; } = DateTime.Now;
    }
}


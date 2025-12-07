using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PowerByte.Web.Models;
using PowerByte.Web.Services;

namespace PowerByte.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IEmailService _emailService;

        public HomeController(ILogger<HomeController> logger, IEmailService emailService)
        {
            _logger = logger;
            _emailService = emailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact([FromBody] ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { 
                    success = false, 
                    message = "Por favor, completa todos los campos correctamente.",
                    errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var emailSent = await _emailService.SendContactEmailAsync(model);
                
                if (emailSent)
                {
                    _logger.LogInformation($"Formulario de contacto enviado exitosamente de {model.Email}");
                    
                    return Json(new { 
                        success = true, 
                        message = "¡Mensaje enviado exitosamente! Te contactaremos pronto." 
                    });
                }
                else
                {
                    _logger.LogWarning($"Error al enviar email de contacto de {model.Email}");
                    
                    return Json(new { 
                        success = false, 
                        message = "Error al enviar el mensaje. Por favor, intenta más tarde." 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al procesar formulario de contacto de {model.Email}");
                
                return Json(new { 
                    success = false, 
                    message = "Error interno del servidor. Por favor, intenta más tarde." 
                });
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

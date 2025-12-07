using Microsoft.AspNetCore.Mvc;
using PowerByte.Web.Data;
using PowerByte.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace PowerByte.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NewsletterController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<NewsletterController> _logger;

        public NewsletterController(ApplicationDbContext context, ILogger<NewsletterController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpPost("subscribe")]
        public async Task<IActionResult> Subscribe([FromBody] NewsletterSubscriber subscriber)
        {
            try
            {
                // Validar el modelo
                if (!ModelState.IsValid)
                {
                    return BadRequest(new { 
                        success = false, 
                        message = "Datos inválidos",
                        errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });
                }

                // Validar que el email no esté vacío
                if (string.IsNullOrWhiteSpace(subscriber.Email))
                {
                    return BadRequest(new { 
                        success = false, 
                        message = "El email es requerido" 
                    });
                }

                // Verificar si la base de datos existe, si no, crearla
                await _context.Database.EnsureCreatedAsync();

                // Verificar si el email ya existe (consulta optimizada)
                var existingSubscriber = await _context.NewsletterSubscribers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Email == subscriber.Email);

                if (existingSubscriber != null)
                {
                    if (existingSubscriber.IsActive)
                    {
                        return Ok(new { 
                            success = false, 
                            message = "Este email ya está suscrito a nuestro boletín." 
                        });
                    }
                    else
                    {
                        // Reactivar suscripción existente
                        existingSubscriber.IsActive = true;
                        existingSubscriber.SubscribedDate = DateTime.Now;
                        existingSubscriber.Source = subscriber.Source ?? "website";
                        _context.NewsletterSubscribers.Update(existingSubscriber);
                        await _context.SaveChangesAsync();
                        
                        _logger.LogInformation($"Suscripción reactivada para {subscriber.Email}");
                        
                        return Ok(new { 
                            success = true, 
                            message = "¡Bienvenido de nuevo! Tu suscripción ha sido reactivada." 
                        });
                    }
                }

                // Crear nueva suscripción
                subscriber.SubscribedDate = DateTime.Now;
                subscriber.IsActive = true;
                subscriber.Source = subscriber.Source ?? "website";
                
                _context.NewsletterSubscribers.Add(subscriber);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Nueva suscripción creada para {subscriber.Email}");

                return Ok(new { 
                    success = true, 
                    message = "¡Gracias! Te has suscrito exitosamente a nuestro boletín." 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al procesar suscripción de newsletter para {subscriber.Email}");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = "Error interno del servidor. Por favor, intenta más tarde." 
                });
            }
        }

        [HttpGet("test-db")]
        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                // Forzar creación de la base de datos
                await _context.Database.EnsureCreatedAsync();
                
                // Verificar que la tabla existe
                var tableExists = await _context.Database.CanConnectAsync();
                
                if (tableExists)
                {
                    // Contar suscriptores existentes
                    var subscriberCount = await _context.NewsletterSubscribers.CountAsync();
                    
                    return Ok(new { 
                        success = true, 
                        message = "Base de datos creada correctamente",
                        subscriberCount = subscriberCount,
                        databasePath = "Data/powerbyte.db"
                    });
                }
                else
                {
                    return StatusCode(500, new { 
                        success = false, 
                        message = "No se pudo crear la base de datos" 
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al probar la base de datos");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = $"Error: {ex.Message}" 
                });
            }
        }

        [HttpPost("unsubscribe")]
        public async Task<IActionResult> Unsubscribe([FromBody] string email)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email))
                {
                    return BadRequest(new { 
                        success = false, 
                        message = "El email es requerido" 
                    });
                }

                var subscriber = await _context.NewsletterSubscribers
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (subscriber == null)
                {
                    return Ok(new { 
                        success = false, 
                        message = "Email no encontrado en nuestra base de datos." 
                    });
                }

                subscriber.IsActive = false;
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Suscripción desactivada para {email}");

                return Ok(new { 
                    success = true, 
                    message = "Te has desuscrito exitosamente de nuestro boletín." 
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al desuscribir {email}");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = "Error interno del servidor. Por favor, intenta más tarde." 
                });
            }
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var totalSubscribers = await _context.NewsletterSubscribers.CountAsync();
                var activeSubscribers = await _context.NewsletterSubscribers.CountAsync(s => s.IsActive);
                var inactiveSubscribers = totalSubscribers - activeSubscribers;

                return Ok(new { 
                    success = true, 
                    totalSubscribers = totalSubscribers,
                    activeSubscribers = activeSubscribers,
                    inactiveSubscribers = inactiveSubscribers
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener estadísticas de newsletter");
                
                return StatusCode(500, new { 
                    success = false, 
                    message = "Error al obtener estadísticas" 
                });
            }
        }
    }
}


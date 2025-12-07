using Microsoft.AspNetCore.Mvc;
using PowerByte.Web.Services;
using System.Globalization;

namespace PowerByte.Web.Controllers
{
    public class PowerByteController : Controller
    {
        private readonly ILogger<PowerByteController> _logger;
        private readonly ISeoService _seoService;

        public PowerByteController(ILogger<PowerByteController> logger, ISeoService seoService)
        {
            _logger = logger;
            _seoService = seoService;
        }

        public IActionResult Index(string culture)
        {
            // Debug: Verificar qué cultura se está recibiendo
            _logger.LogInformation($"Culture parameter received: {culture}");
            _logger.LogInformation($"Current Culture: {CultureInfo.CurrentCulture.Name}");
            _logger.LogInformation($"Current UI Culture: {CultureInfo.CurrentUICulture.Name}");

            // Si no hay cultura en la URL, redirigir a la por defecto
            if (string.IsNullOrEmpty(culture))
            {
                return RedirectToAction("Index", new { culture = "es" });
            }

            // Configurar SEO para la página
            ViewBag.Seo = _seoService.GetSeoForPage("index");

            return View();
        }

        // Rutas específicas para SEO (SPA routes)
        public IActionResult About()
        {
            ViewBag.Seo = _seoService.GetSeoForPage("about");
            ViewBag.Section = "about";
            return View("Index");
        }

        public IActionResult Services()
        {
            ViewBag.Seo = _seoService.GetSeoForPage("services");
            ViewBag.Section = "services";
            return View("Index");
        }

        public IActionResult Portfolio()
        {
            ViewBag.Seo = _seoService.GetSeoForPage("portfolio");
            ViewBag.Section = "portfolio";
            return View("Index");
        }

        public IActionResult Contact()
        {
            ViewBag.Seo = _seoService.GetSeoForPage("contact");
            ViewBag.Section = "contact";
            return View("Index");
        }

        public IActionResult ChangeLanguage(string culture, string returnUrl)
        {
            if (string.IsNullOrEmpty(culture) || (culture != "es" && culture != "en"))
            {
                culture = "es";
            }

            _logger.LogInformation($"Changing language to: {culture}");
            _logger.LogInformation($"Return URL: {returnUrl}");

            // Si no hay returnUrl, ir a la página principal
            if (string.IsNullOrEmpty(returnUrl))
            {
                return RedirectToAction("Index", new { culture = culture });
            }

            // Procesar la URL de retorno
            string targetPath = "/";

            try
            {
                // Limpiar la URL
                if (returnUrl.StartsWith("/"))
                {
                    targetPath = returnUrl;
                }
                else
                {
                    targetPath = "/" + returnUrl;
                }

                // Remover cultura existente si la hay
                if (targetPath.StartsWith("/es/") || targetPath.StartsWith("/en/"))
                {
                    targetPath = targetPath.Substring(3);
                }

                // Asegurar que empiece con /
                if (!targetPath.StartsWith("/"))
                {
                    targetPath = "/" + targetPath;
                }

                // Construir la nueva URL con la cultura
                var newUrl = $"/{culture}{targetPath}";

                _logger.LogInformation($"Redirecting to: {newUrl}");

                return Redirect(newUrl);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing return URL: {returnUrl}", returnUrl);
                return RedirectToAction("Index", new { culture = culture });
            }
        }
    }
}
using Microsoft.AspNetCore.Mvc;

namespace PowerByte.Web.Controllers
{
    public class XmlController : Controller
    {
        private readonly IConfiguration _configuration;

        public XmlController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Route("sitemap.xml")]
        [ResponseCache(Duration = 86400)]
        public IActionResult Sitemap()
        {
            try
            {
                var baseUrl = _configuration["SeoSettings:BaseUrl"];
                if (baseUrl?.EndsWith('/') == true)
                {
                    baseUrl = baseUrl.TrimEnd('/');
                }

                var sitemapXml = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                    <urlset xmlns=""http://www.sitemaps.org/schemas/sitemap/0.9"">
                                    <url>
                                    <loc>{baseUrl}/</loc>
                                    <lastmod>{DateTime.UtcNow:yyyy-MM-dd}</lastmod>
                                    <changefreq>daily</changefreq>
                                    <priority>1.0</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/es/</loc>
                                        <lastmod>{DateTime.UtcNow:yyyy-MM-dd}</lastmod>
                                        <changefreq>daily</changefreq>
                                        <priority>0.9</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/en/</loc>
                                        <lastmod>{DateTime.UtcNow:yyyy-MM-dd}</lastmod>
                                        <changefreq>daily</changefreq>
                                        <priority>0.9</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/about</loc>
                                        <lastmod>{DateTime.UtcNow.AddDays(-1):yyyy-MM-dd}</lastmod>
                                        <changefreq>monthly</changefreq>
                                        <priority>0.8</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/services</loc>
                                        <lastmod>{DateTime.UtcNow.AddDays(-2):yyyy-MM-dd}</lastmod>
                                        <changefreq>monthly</changefreq>
                                        <priority>0.8</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/portfolio</loc>
                                        <lastmod>{DateTime.UtcNow.AddDays(-2):yyyy-MM-dd}</lastmod>
                                        <changefreq>monthly</changefreq>
                                        <priority>0.8</priority>
                                    </url>
                                    <url>
                                        <loc>{baseUrl}/contact</loc>
                                        <lastmod>{DateTime.UtcNow.AddDays(-3):yyyy-MM-dd}</lastmod>
                                        <changefreq>monthly</changefreq>
                                        <priority>0.7</priority>
                                    </url>
                                    </urlset>";

                Response.Headers["X-Content-Type-Options"] = "nosniff";
                Response.Headers["Cache-Control"] = "public, max-age=86400";
                return Content(sitemapXml, "application/xml; charset=utf-8");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error generando sitemap: {ex.Message}");
            }
        }

        [Route("robots.txt")]
        public IActionResult Robots()
        {
            var baseUrl = _configuration["SeoSettings:BaseUrl"];
            if (baseUrl?.EndsWith('/') == true)
            {
                baseUrl = baseUrl.TrimEnd('/');
            }

            var robotsContent = $@"User-agent: *
                                   Allow: /

                                   # Allowlist crawlers
                                   User-agent: facebookexternalhit
                                   Allow: /
                                   User-agent: Twitterbot
                                   Allow: /
                                   User-agent: LinkedInBot
                                   Allow: /

                                   # Sitemap
                                   Sitemap: {baseUrl}/sitemap.xml

                                   # Crawl-delay
                                   Crawl-delay: 1

                                   # Disallow admin areas
                                   Disallow: /admin/
                                   Disallow: /api/
                                   Disallow: /Data/
                                   Disallow: /Views/
                                   Disallow: /Controllers/
                                   Disallow: /Models/
                                   Disallow: /Services/

                                   # Allow important pages
                                   Allow: /about
                                   Allow: /services
                                   Allow: /contact
                                   Allow: /es/
                                   Allow: /en/
                                   Allow: /images/
                                   Allow: /css/
                                   Allow: /js/";

            return Content(robotsContent, "text/plain; charset=utf-8");
        }
    }
}

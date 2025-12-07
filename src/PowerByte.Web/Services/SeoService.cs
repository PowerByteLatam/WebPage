using PowerByte.Web.Models;

namespace PowerByte.Web.Services
{
    public interface ISeoService
    {
        SeoViewModel GetSeoForPage(string pageName, string? customTitle = null, string? customDescription = null);
        string GenerateStructuredData(string pageName);
    }

    public class SeoService : ISeoService
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _environment;

        public SeoService(IConfiguration configuration, IWebHostEnvironment environment)
        {
            _configuration = configuration;
            _environment = environment;
        }

        public SeoViewModel GetSeoForPage(string pageName, string? customTitle = null, string? customDescription = null)
        {
            // Crear SeoViewModel con configuración base
            var seo = CreateBaseSeoViewModel();
            
            // Aplicar configuración específica por página
            return ApplyPageSpecificSeo(seo, pageName, customTitle, customDescription);
        }

        private SeoViewModel CreateBaseSeoViewModel()
        {
            // Leer TODA la configuración desde appsettings.json
            var baseUrl = _configuration["SeoSettings:BaseUrl"];
            var defaultImage = _configuration["SeoSettings:DefaultImage"];
            var defaultTitle = _configuration["SeoSettings:DefaultTitle"];
            var defaultDescription = _configuration["SeoSettings:DefaultDescription"];
            var defaultKeywords = _configuration["SeoSettings:DefaultKeywords"];
            var author = _configuration["SeoSettings:Author"];
            var language = _configuration["SeoSettings:Language"];
            var locale = _configuration["SeoSettings:Locale"];
            var siteName = _configuration["SeoSettings:SiteName"];
            var twitterHandle = _configuration["SeoSettings:TwitterHandle"];
            var facebookAppId = _configuration["SeoSettings:FacebookAppId"];
            var googleAnalyticsId = _configuration["SeoSettings:GoogleAnalyticsId"];
            var googleTagManagerId = _configuration["SeoSettings:GoogleTagManagerId"];
            var googleSiteVerification = _configuration["SeoSettings:GoogleSiteVerification"];
            var revisitAfter = _configuration["SeoSettings:RevisitAfter"];
            var themeColor = _configuration["SeoSettings:ThemeColor"];
            var msApplicationTileColor = _configuration["SeoSettings:MsApplicationTileColor"];
            var mobileWebAppCapable = _configuration["SeoSettings:MobileWebAppCapable"];
            var appleMobileWebAppStatusBarStyle = _configuration["SeoSettings:AppleMobileWebAppStatusBarStyle"];
            var appleMobileWebAppTitle = _configuration["SeoSettings:AppleMobileWebAppTitle"];

            return new SeoViewModel
            {
                Title = defaultTitle ?? "",
                Description = defaultDescription ?? "",
                Keywords = defaultKeywords ?? "",
                ImageUrl = defaultImage ?? "",
                Author = author ?? "",
                Language = language ?? "es-CO",
                Locale = locale ?? "es_CO",
                SiteName = siteName ?? "",
                TwitterHandle = twitterHandle ?? "",
                FacebookAppId = facebookAppId ?? "",
                GoogleAnalyticsId = googleAnalyticsId ?? "",
                GoogleTagManagerId = googleTagManagerId ?? "",
                GoogleSiteVerification = googleSiteVerification ?? "",
                RevisitAfter = revisitAfter ?? "",
                ThemeColor = themeColor ?? "",
                MsApplicationTileColor = msApplicationTileColor ?? "",
                MobileWebAppCapable = mobileWebAppCapable ?? "",
                AppleMobileWebAppStatusBarStyle = appleMobileWebAppStatusBarStyle ?? "",
                AppleMobileWebAppTitle = appleMobileWebAppTitle ?? ""
            };
        }

        private SeoViewModel ApplyPageSpecificSeo(SeoViewModel seo, string pageName, string? customTitle, string? customDescription)
        {
            // Obtener baseUrl de la configuración una sola vez
            var baseUrl = _configuration["SeoSettings:BaseUrl"];
            
            return pageName.ToLower() switch
            {
                "index" => new SeoViewModel
                {
                    Title = customTitle ?? "PowerByte • Soluciones digitales a la Medida | Desarrollo Web Colombia",
                    Description = customDescription ?? "PowerByte: Soluciones digitales a la medida. Desarrollo web, diseño gráfico, hosting, dominios y software empresarial. Transformamos tu negocio con tecnología.",
                    Keywords = "PowerByte, soluciones digitales Colombia, desarrollo web, diseño gráfico, hosting, dominios, software empresarial, tecnología, transformación digital",
                    CanonicalUrl = $"{baseUrl}/",
                    ImageUrl = $"{baseUrl}/images/seo/logo.webp",
                    Author = seo.Author,
                    Language = seo.Language,
                    Locale = seo.Locale,
                    SiteName = seo.SiteName,
                    TwitterHandle = seo.TwitterHandle,
                    FacebookAppId = seo.FacebookAppId,
                    GoogleAnalyticsId = seo.GoogleAnalyticsId,
                    GoogleTagManagerId = seo.GoogleTagManagerId,
                    GoogleSiteVerification = seo.GoogleSiteVerification,
                    RevisitAfter = seo.RevisitAfter,
                    ThemeColor = seo.ThemeColor,
                    MsApplicationTileColor = seo.MsApplicationTileColor,
                    MobileWebAppCapable = seo.MobileWebAppCapable,
                    AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                    AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                    StructuredData = GenerateStructuredData("index")
                },
                "about" => new SeoViewModel
                {
                    Title = customTitle ?? "Nosotros - PowerByte | Conoce nuestro equipo de desarrollo",
                    Description = customDescription ?? "Conoce a nuestro equipo de profesionales en desarrollo web y soluciones digitales. PowerByte: más de 5 años creando soluciones tecnológicas a la medida.",
                    Keywords = "nosotros PowerByte, equipo desarrollo web, profesionales tecnología, historia empresa, misión, visión, valores, Colombia",
                    CanonicalUrl = $"{baseUrl}#about",
                    ImageUrl = $"{baseUrl}/images/seo/logo.webp",
                    Author = seo.Author,
                    Language = seo.Language,
                    Locale = seo.Locale,
                    SiteName = seo.SiteName,
                    TwitterHandle = seo.TwitterHandle,
                    FacebookAppId = seo.FacebookAppId,
                    GoogleAnalyticsId = seo.GoogleAnalyticsId,
                    GoogleTagManagerId = seo.GoogleTagManagerId,
                    GoogleSiteVerification = seo.GoogleSiteVerification,
                    RevisitAfter = seo.RevisitAfter,
                    ThemeColor = seo.ThemeColor,
                    MsApplicationTileColor = seo.MsApplicationTileColor,
                    MobileWebAppCapable = seo.MobileWebAppCapable,
                    AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                    AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                    StructuredData = GenerateStructuredData("about")
                },
                "services" => new SeoViewModel
                {
                    Title = customTitle ?? "Servicios - PowerByte | Desarrollo web y soluciones digitales",
                    Description = customDescription ?? "Servicios completos de desarrollo web, diseño gráfico, hosting, dominios y software empresarial. Soluciones digitales profesionales en Colombia.",
                    Keywords = "servicios PowerByte, desarrollo web, diseño gráfico, hosting, dominios, software empresarial, soluciones digitales, Colombia",
                    CanonicalUrl = $"{baseUrl}#services",
                    ImageUrl = $"{baseUrl}/images/seo/logo.webp",
                    Author = seo.Author,
                    Language = seo.Language,
                    Locale = seo.Locale,
                    SiteName = seo.SiteName,
                    TwitterHandle = seo.TwitterHandle,
                    FacebookAppId = seo.FacebookAppId,
                    GoogleAnalyticsId = seo.GoogleAnalyticsId,
                    GoogleTagManagerId = seo.GoogleTagManagerId,
                    GoogleSiteVerification = seo.GoogleSiteVerification,
                    RevisitAfter = seo.RevisitAfter,
                    ThemeColor = seo.ThemeColor,
                    MsApplicationTileColor = seo.MsApplicationTileColor,
                    MobileWebAppCapable = seo.MobileWebAppCapable,
                    AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                    AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                    StructuredData = GenerateStructuredData("services")
                },
                 "portfolio" => new SeoViewModel
                 {
                     Title = customTitle ?? "Portfolio - PowerByte | Nuestros proyectos y trabajos",
                     Description = customDescription ?? "Conoce nuestro portfolio de proyectos exitosos. PowerByte: desarrollo web, diseño gráfico y soluciones digitales que transforman negocios.",
                     Keywords = "portfolio PowerByte, proyectos desarrollo web, trabajos diseño gráfico, casos éxito, proyectos realizados, Colombia",
                     CanonicalUrl = $"{baseUrl}/portfolio",
                     ImageUrl = $"{baseUrl}/images/seo/logo.webp",
                     Author = seo.Author,
                     Language = seo.Language,
                     Locale = seo.Locale,
                     SiteName = seo.SiteName,
                     TwitterHandle = seo.TwitterHandle,
                     FacebookAppId = seo.FacebookAppId,
                     GoogleAnalyticsId = seo.GoogleAnalyticsId,
                     GoogleTagManagerId = seo.GoogleTagManagerId,
                     GoogleSiteVerification = seo.GoogleSiteVerification,
                     RevisitAfter = seo.RevisitAfter,
                     ThemeColor = seo.ThemeColor,
                     MsApplicationTileColor = seo.MsApplicationTileColor,
                     MobileWebAppCapable = seo.MobileWebAppCapable,
                     AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                     AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                     StructuredData = GenerateStructuredData("portfolio")
                 },
                 "contact" => new SeoViewModel
                 {
                     Title = customTitle ?? "Contacto - PowerByte | Contáctanos para tu proyecto",
                     Description = customDescription ?? "Contáctanos para desarrollar tu proyecto digital. PowerByte: atención personalizada, asesoría profesional y el mejor servicio en desarrollo web.",
                     Keywords = "contacto PowerByte, asesoría desarrollo web, consulta proyectos, información contacto, teléfono, email, Cartagena",
                     CanonicalUrl = $"{baseUrl}/contact",
                     ImageUrl = $"{baseUrl}/images/seo/logo.webp",
                     Author = seo.Author,
                     Language = seo.Language,
                     Locale = seo.Locale,
                     SiteName = seo.SiteName,
                     TwitterHandle = seo.TwitterHandle,
                     FacebookAppId = seo.FacebookAppId,
                     GoogleAnalyticsId = seo.GoogleAnalyticsId,
                     GoogleTagManagerId = seo.GoogleTagManagerId,
                     GoogleSiteVerification = seo.GoogleSiteVerification,
                     RevisitAfter = seo.RevisitAfter,
                     ThemeColor = seo.ThemeColor,
                     MsApplicationTileColor = seo.MsApplicationTileColor,
                     MobileWebAppCapable = seo.MobileWebAppCapable,
                     AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                     AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                     StructuredData = GenerateStructuredData("contact")
                 },
                _ => new SeoViewModel
                {
                    Title = customTitle ?? seo.Title,
                    Description = customDescription ?? seo.Description,
                    Keywords = seo.Keywords,
                    CanonicalUrl = $"{baseUrl}/{pageName.ToLower()}",
                    ImageUrl = seo.ImageUrl,
                    Author = seo.Author,
                    Language = seo.Language,
                    Locale = seo.Locale,
                    SiteName = seo.SiteName,
                    TwitterHandle = seo.TwitterHandle,
                    FacebookAppId = seo.FacebookAppId,
                    GoogleAnalyticsId = seo.GoogleAnalyticsId,
                    GoogleTagManagerId = seo.GoogleTagManagerId,
                    GoogleSiteVerification = seo.GoogleSiteVerification,
                    RevisitAfter = seo.RevisitAfter,
                    ThemeColor = seo.ThemeColor,
                    MsApplicationTileColor = seo.MsApplicationTileColor,
                    MobileWebAppCapable = seo.MobileWebAppCapable,
                    AppleMobileWebAppStatusBarStyle = seo.AppleMobileWebAppStatusBarStyle,
                    AppleMobileWebAppTitle = seo.AppleMobileWebAppTitle,
                    StructuredData = GenerateStructuredData("default")
                }
            };
        }

        public string GenerateStructuredData(string pageName)
        {
            var baseUrl = _configuration["SeoSettings:BaseUrl"];
            
            // Datos estructurados específicos por página
             return pageName.ToLower() switch
             {
                 "index" => GenerateOrganizationSchema(baseUrl),
                 "about" => GenerateAboutPageSchema(baseUrl),
                 "services" => GenerateServicesSchema(baseUrl),
                 "portfolio" => GeneratePortfolioSchema(baseUrl),
                 "contact" => GenerateContactPageSchema(baseUrl),
                 _ => GenerateOrganizationSchema(baseUrl)
             };
        }

        private string GenerateOrganizationSchema(string baseUrl)
        {
            var organization = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Organization",
                ["name"] = "PowerByte Latam",
                ["alternateName"] = "PowerByte",
                ["description"] = "Empresa especializada en desarrollo web, diseño gráfico, hosting, dominios y soluciones digitales a la medida en Colombia",
                ["url"] = baseUrl,
                ["logo"] = new Dictionary<string, object>
                {
                    ["@type"] = "ImageObject",
                    ["url"] = $"{baseUrl}/images/seo/logo.webp",
                    ["width"] = 300,
                    ["height"] = 100
                },
                ["image"] = $"{baseUrl}/images/seo/logo.webp",
                ["telephone"] = "+57-301-255-0304",
                ["email"] = "contacto@powerbytelatam.com",
                ["address"] = new Dictionary<string, object>
                {
                    ["@type"] = "PostalAddress",
                    ["streetAddress"] = "KR 58C, #47-30, La Floresta",
                    ["addressLocality"] = "Cartagena",
                    ["addressRegion"] = "Bolívar",
                    ["postalCode"] = "130001",
                    ["addressCountry"] = "CO"
                },
                ["geo"] = new Dictionary<string, object>
                {
                    ["@type"] = "GeoCoordinates",
                    ["latitude"] = 10.3965,
                    ["longitude"] = -75.4915
                },
                ["sameAs"] = new[]
                {
                    "https://www.facebook.com/PowerByteLatam",
                    "https://www.instagram.com/PowerByteLatam",
                    "https://www.linkedin.com/company/powerbyte-latam",
                    "https://twitter.com/PowerByteLatam"
                },
                ["foundingDate"] = "2019",
                ["numberOfEmployees"] = "5-10",
                ["areaServed"] = new[]
                {
                    new Dictionary<string, object>
                    {
                        ["@type"] = "Country",
                        ["name"] = "Colombia"
                    }
                },
                ["hasOfferCatalog"] = new Dictionary<string, object>
                {
                    ["@type"] = "OfferCatalog",
                    ["name"] = "Servicios Digitales",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["itemOffered"] = new Dictionary<string, object>
                            {
                                ["@type"] = "Service",
                                ["name"] = "Desarrollo Web",
                                ["description"] = "Desarrollo de sitios web profesionales y aplicaciones web"
                            }
                        },
                        new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["itemOffered"] = new Dictionary<string, object>
                            {
                                ["@type"] = "Service",
                                ["name"] = "Diseño Gráfico",
                                ["description"] = "Servicios de diseño gráfico y branding"
                            }
                        },
                        new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["itemOffered"] = new Dictionary<string, object>
                            {
                                ["@type"] = "Service",
                                ["name"] = "Hosting y Dominios",
                                ["description"] = "Servicios de hosting web y registro de dominios"
                            }
                        }
                    }
                }
            };

            return System.Text.Json.JsonSerializer.Serialize(organization);
        }

        private string GenerateAboutPageSchema(string baseUrl)
        {
            var aboutPage = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "AboutPage",
                ["name"] = "Nosotros - PowerByte Latam",
                ["description"] = "Conoce a nuestro equipo de profesionales en desarrollo web y soluciones digitales",
                ["url"] = $"{baseUrl}/about",
                ["mainEntity"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = "PowerByte Latam",
                    ["foundingDate"] = "2019",
                    ["numberOfEmployees"] = "5-10",
                    ["description"] = "Equipo especializado en desarrollo web y soluciones digitales"
                }
            };

            return System.Text.Json.JsonSerializer.Serialize(aboutPage);
        }

        private string GenerateServicesSchema(string baseUrl)
        {
            var servicesPage = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "Service",
                ["name"] = "Servicios Digitales PowerByte",
                ["description"] = "Servicios completos de desarrollo web, diseño gráfico, hosting y dominios",
                ["url"] = $"{baseUrl}/services",
                ["provider"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = "PowerByte Latam",
                    ["url"] = baseUrl
                },
                ["areaServed"] = new Dictionary<string, object>
                {
                    ["@type"] = "Country",
                    ["name"] = "Colombia"
                },
                ["hasOfferCatalog"] = new Dictionary<string, object>
                {
                    ["@type"] = "OfferCatalog",
                    ["name"] = "Servicios Digitales",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["itemOffered"] = new Dictionary<string, object>
                            {
                                ["@type"] = "Service",
                                ["name"] = "Desarrollo Web",
                                ["description"] = "Desarrollo de sitios web profesionales y aplicaciones web"
                            }
                        },
                        new Dictionary<string, object>
                        {
                            ["@type"] = "Offer",
                            ["itemOffered"] = new Dictionary<string, object>
                            {
                                ["@type"] = "Service",
                                ["name"] = "Diseño Gráfico",
                                ["description"] = "Servicios de diseño gráfico y branding"
                            }
                        }
                    }
                }
            };

            return System.Text.Json.JsonSerializer.Serialize(servicesPage);
        }

        private string GeneratePortfolioSchema(string baseUrl)
        {
            var portfolioPage = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "CollectionPage",
                ["name"] = "Portfolio - PowerByte Latam",
                ["description"] = "Conoce nuestro portfolio de proyectos exitosos en desarrollo web y diseño gráfico",
                ["url"] = $"{baseUrl}/portfolio",
                ["mainEntity"] = new Dictionary<string, object>
                {
                    ["@type"] = "ItemList",
                    ["name"] = "Proyectos PowerByte",
                    ["description"] = "Colección de proyectos realizados por PowerByte Latam",
                    ["numberOfItems"] = "10+",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object>
                        {
                            ["@type"] = "CreativeWork",
                            ["name"] = "Desarrollo Web Corporativo",
                            ["description"] = "Sitios web empresariales con diseño responsive"
                        },
                        new Dictionary<string, object>
                        {
                            ["@type"] = "CreativeWork", 
                            ["name"] = "Diseño Gráfico",
                            ["description"] = "Identidad visual y material gráfico corporativo"
                        }
                    }
                }
            };

            return System.Text.Json.JsonSerializer.Serialize(portfolioPage);
        }

        private string GenerateContactPageSchema(string baseUrl)
        {
            var contactPage = new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "ContactPage",
                ["name"] = "Contacto - PowerByte Latam",
                ["description"] = "Contáctanos para desarrollar tu proyecto digital",
                ["url"] = $"{baseUrl}/contact",
                ["mainEntity"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = "PowerByte Latam",
                    ["telephone"] = "+57-301-255-0304",
                    ["email"] = "contacto@powerbytelatam.com",
                    ["address"] = new Dictionary<string, object>
                    {
                        ["@type"] = "PostalAddress",
                        ["streetAddress"] = "KR 58C, #47-30, La Floresta",
                        ["addressLocality"] = "Cartagena",
                        ["addressRegion"] = "Bolívar",
                        ["postalCode"] = "130001",
                        ["addressCountry"] = "CO"
                    }
                }
            };

            return System.Text.Json.JsonSerializer.Serialize(contactPage);
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using PowerByte.Web.Services;
using System.Xml;

namespace PowerByte.Web.Controllers
{
    public class SeoController : Controller
    {
        private readonly ISeoService _seoService;
        private readonly IConfiguration _configuration;

        public SeoController(ISeoService seoService, IConfiguration configuration)
        {
            _seoService = seoService;
            _configuration = configuration;
        }


        private void WriteUrl(XmlWriter writer, string url, DateTime lastModified, string priority, string changeFrequency)
        {
            writer.WriteStartElement("url");
            writer.WriteElementString("loc", url);
            writer.WriteElementString("lastmod", lastModified.ToString("yyyy-MM-dd"));
            writer.WriteElementString("changefreq", changeFrequency);
            writer.WriteElementString("priority", priority);
            writer.WriteEndElement();
        }
    }
}

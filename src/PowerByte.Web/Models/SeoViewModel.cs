namespace PowerByte.Web.Models
{
    public class SeoViewModel
    {
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Keywords { get; set; } = "";
        public string CanonicalUrl { get; set; } = "";
        public string ImageUrl { get; set; } = "";
        public string Author { get; set; } = "";
        public string Language { get; set; } = "";
        public string Locale { get; set; } = "";
        public string SiteName { get; set; } = "";
        public string TwitterHandle { get; set; } = "";
        public string FacebookAppId { get; set; } = "";
        public string GoogleAnalyticsId { get; set; } = "";
        public string GoogleTagManagerId { get; set; } = "";
        public string GoogleSiteVerification { get; set; } = "";
        public string RevisitAfter { get; set; } = "";
        public string ThemeColor { get; set; } = "";
        public string MsApplicationTileColor { get; set; } = "";
        public string MobileWebAppCapable { get; set; } = "";
        public string AppleMobileWebAppStatusBarStyle { get; set; } = "";
        public string AppleMobileWebAppTitle { get; set; } = "";
        public bool NoIndex { get; set; } = false;
        public bool NoFollow { get; set; } = false;
        public string StructuredData { get; set; } = "";
    }
}

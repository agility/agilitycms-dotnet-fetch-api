namespace Agility.NET.FetchAPI.Helpers
{
    public class AppSettings
    {
        public string InstanceGUID { get; set; }
        public string SecurityKey { get; set; }
        public string WebsiteName { get; set; }
        public string FetchAPIKey { get; set; }
        public string PreviewAPIKey { get; set; }
        public string Locales { get; set; }
        public string ChannelName { get; set; }
        public int CacheInMinutes { get; set; }

        /// <summary>
        /// Optional. Names the app making the requests, such as "prod-website" or "staging-website", so API
        /// usage can be reported by where it comes from. Sent on every request as the <c>Agility-Source</c>
        /// header. At most 64 characters of letters, digits, spaces and <c>_ . : / -</c>. Null or empty sends
        /// no header. A label, not a credential.
        /// </summary>
        public string Source { get; set; }
    }
}
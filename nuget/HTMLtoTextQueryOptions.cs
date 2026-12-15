using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.HTMLtoText
{
    /// <summary>
    /// Query options for the HTML to Text API
    /// </summary>
    public class HTMLtoTextQueryOptions
    {
        /// <summary>
        /// The HTML to convert to text
        /// </summary>
        [JsonProperty("html")]
        public string Html { get; set; }

        /// <summary>
        /// auto (default): the main article, or all visible text when no article is found or the document is an email or short table-layout page that article extraction would mostly drop; article: the main article only; full: all visible text minus navigation, sidebars and banners, for emails, homepages and other non-article HTML
        /// </summary>
        [JsonProperty("mode")]
        public string Mode { get; set; }
    }
}

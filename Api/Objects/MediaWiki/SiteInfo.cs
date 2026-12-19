using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    public sealed class SiteInfo {
        [JsonPropertyName("general")]
        public GeneralInfo? General { get; init; }
        
        [JsonPropertyName("namespaces")]
        public Dictionary<string, Namespace>? Namespaces { get; init; }
        
        public sealed class GeneralInfo {
            [JsonPropertyName("mainpage")]
            public string? MainPage { get; init; }
            
            [JsonPropertyName("base")]
            public string? BaseUrl { get; init; }
            
            [JsonPropertyName("sitename")]
            public string? SiteName { get; init; }
            
            [JsonPropertyName("mainpageisdomainroot")]
            public bool MainPageIsDomainRoot { get; init; }
            
            [JsonPropertyName("logo")]
            public string? Logo { get; init; }
            
            [JsonPropertyName("generator")]
            public string? Generator { get; init; }
            
            [JsonPropertyName("phpversion")]
            public string? PhpVersion { get; init; }
        }
    }
}

using System;
using System.Text.Json.Serialization;

namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    [Serializable]
    public sealed class Namespace {
        [JsonPropertyName("id")]
        public int Id { get; init; }
        
        [JsonPropertyName("case")]
        public string? Case { get; init; }
        
        [JsonPropertyName("name")]
        public string? Name { get; init; }
        
        [JsonPropertyName("subpages")]
        public bool Subpages { get; init; }
        
        [JsonPropertyName("canonical")]
        public string? Canonical { get; init; }
        
        [JsonPropertyName("content")]
        public bool Content { get; init; }
        
        [JsonPropertyName("nonincludable")]
        public bool NonIncludable { get; init; }
        
        public static implicit operator Namespaces( Namespace ns )
            => (Namespaces) ns.Id;
    }
}

using System.Text.Json.Serialization;

namespace Nucleus.Wiki.Api.Objects.Requests {
    internal sealed class Query<T> {
        [JsonPropertyName("query")]
        public required T Value { get; init; }
    }
}

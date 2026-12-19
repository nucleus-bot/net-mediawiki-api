using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Nucleus.Wiki.Api.Objects.MediaWiki;
using Nucleus.Wiki.Api.Objects.Requests;
using TheElm.Collections;
using TheElm.Text.Json;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public ValueTask<WikiToken?> GetTokenAsync( CancellationToken cancellation = default )
            => this.GetTokenAsync(WikiTokenType.CSRF, cancellation);
        
        public async ValueTask<WikiToken?> GetTokenAsync( WikiTokenType types, CancellationToken cancellation = default ) {
            using (
                HttpRequestMessage request = this.ApiGet(new Dictionary<string, string> {
                    ["action"] = "query",
                    ["meta"] = "tokens",
                    ["type"] = types.Join('|')
                        .Replace("_", string.Empty)
                        .ToLowerInvariant(),
                })
            ) {
                this.Logger.LogDebug("Sending request to get Tokens for {0s}", types.Join(", "));
                using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                    if ( !response.IsSuccessStatusCode ) {
                        this.Logger.LogWarning("Failed to get Tokens: {0i}", (int) response.StatusCode);
                        
                    } else if (
                        await response.Content.ReadFromJsonAsync<Query<JsonObject>>(this.Json, cancellation) is {Value: JsonObject query}
                        && query.TryGetPropertyValue("tokens", out JsonObject? tokens)
                    ) {
                        return tokens.Deserialize<WikiToken>(this.Json);
                    }
                }
            }
            
            return null;
        }
    }
}

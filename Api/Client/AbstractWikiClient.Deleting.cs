using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Nucleus.Wiki.Api.Objects.MediaWiki;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public ValueTask<int> DeletePagesAsync( IEnumerable<string> titles, string? reason = null, CancellationToken cancellation = default )
            => this.DeletePagesAsync(titles.ToAsyncEnumerable(), reason, cancellation);
        
        public async ValueTask<int> DeletePagesAsync( IAsyncEnumerable<string> titles, string? reason = null, CancellationToken cancellation = default ) {
            int count = 0;
            
            if ( await this.GetTokenAsync(cancellation) is not {CsrfToken: not null} token ) {
                this.Logger.LogWarning("Unable to delete, could not obtain CSRF token");
            } else {
                await foreach( string title in titles.WithCancellation(cancellation) ) {
                    if ( await this.DeletePageCoreAsync(token, title, reason, cancellation) ) {
                        count++;
                    }
                }
            }
            
            return count;
        }
        
        public async ValueTask<bool> DeletePageAsync( string title, string? reason = null, CancellationToken cancellation = default )
            => await this.GetTokenAsync(cancellation) is WikiToken token
            && await this.DeletePageCoreAsync(token, title, reason, cancellation);
        
        private async ValueTask<bool> DeletePageCoreAsync( WikiToken token, string title, string? reason, CancellationToken cancellation = default ) {
            if ( token is not {CsrfToken: string csrf} ) {
                return false;
            }
            
            Dictionary<string, string> parameters = new() {
                ["action"] = "delete",
                ["page"] = title,
                ["token"] = csrf,
            };
            
            if ( reason is not null ) {
                parameters["reason"] = reason;
            }
            
            using ( HttpRequestMessage request = this.ApiPost(parameters) ) {
                this.Logger.LogDebug("Deleting page \"{0s}\"", title);
                using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                    return response.IsSuccessStatusCode
                        && await response.Content.ReadFromJsonAsync<JsonObject>(cancellation) is JsonObject payload
                        && !payload.TryGetPropertyValue("error", out _);
                }
            }
        }
    }
}

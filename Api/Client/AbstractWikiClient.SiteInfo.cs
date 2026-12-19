using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Nucleus.Wiki.Api.Objects.MediaWiki;
using Nucleus.Wiki.Api.Objects.Requests;
using TheElm.Literals;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public ValueTask<SiteInfo?> QuerySiteInfoAsync( CancellationToken cancellation = default )
            => this.QuerySiteInfoCoreAsync([ "general", "namespaces" ], cancellation);
        
        private async ValueTask<SiteInfo?> QuerySiteInfoCoreAsync( IEnumerable<string> props, CancellationToken cancellation = default ) {
            using (
                HttpRequestMessage request = this.ApiGet(new Dictionary<string, string> {
                    ["action"] = "query",
                    ["meta"] = "siteinfo",
                    ["siprop"] = props.Join('|'),
                })
            ) {
                this.Logger.LogDebug("Requesting site info..");
                using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                    if ( !response.IsSuccessStatusCode ) {
                        return null;
                    }
                    
                    return (await response.Content.ReadFromJsonAsync<Query<SiteInfo>>(this.Json, cancellation))?.Value;
                }
            }
        }
    }
}

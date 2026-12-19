using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TheElm.Collections;
using TheElm.Literals;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public ValueTask<int> PurgeTitlesAsync( IEnumerable<string> titles, CancellationToken cancellation = default )
            => this.PurgeTitlesAsync(titles.ToAsyncEnumerable(), cancellation);
        
        public async ValueTask<int> PurgeTitlesAsync( IAsyncEnumerable<string> titles, CancellationToken cancellation = default ) {
            int count = 0;
            
            await foreach ( string[] partitioned in titles.PartitionAsync(50, cancellation) ) {
                if ( !await this.PurgeTitlesCoreAsync(partitioned, cancellation) ) {
                    break;
                }
                
                count += partitioned.Length;
                await Task.Delay(TimeSpan.FromSeconds(1), cancellation);
            }
            
            return count;
        }
        
        private async ValueTask<bool> PurgeTitlesCoreAsync( string[] titles, CancellationToken cancellation = default ) {
            this.Logger.LogDebug("Purging {0i:N0} titles, {1s} - {2s}", titles.Length, titles.First(), titles.Last());
            
            using (
                HttpRequestMessage request = this.ApiPost(new Dictionary<string, string> {
                    ["action"] = "purge",
                    ["titles"] = titles.Join('|'),
                })
            ) {
                using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                    return response.IsSuccessStatusCode;
                }
            }
        }
    }
}

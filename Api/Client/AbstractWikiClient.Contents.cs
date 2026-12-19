using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using Microsoft.Extensions.Logging;
using Nucleus.Wiki.Api.Objects.MediaWiki;
using TheElm.Collections;
using TheElm.Literals;
using TheElm.Text.Json;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public IAsyncEnumerable<Page> GetPagesAsync( IEnumerable<string> titles, CancellationToken cancellation = default )
            => this.GetPagesAsync(titles.ToAsyncEnumerable(), cancellation);
        
        public IAsyncEnumerable<Page> GetPagesAsync( IAsyncEnumerable<string> titles, CancellationToken cancellation = default )
            => titles.PartitionAsync(50, cancellation)
                .SelectMany(array => this.GetPagesCoreAsync(array, cancellation));
        
        private async IAsyncEnumerable<Page> GetPagesCoreAsync( IEnumerable<string> titles, [EnumeratorCancellation] CancellationToken cancellation = default ) {
            using (
                HttpRequestMessage request = this.ApiGet(new Dictionary<string, string> {
                    ["action"] = "query",
                    ["prop"] = "revisions",
                    ["titles"] = titles.Join('|'),
                    ["rvprop"] = "content",
                    ["rvslots"] = "main",
                })
            ) {
                this.Logger.LogDebug("Querying pages..");
                using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                    if ( !response.IsSuccessStatusCode ) {
                        yield break;
                    }
                    
                    if (
                        await JsonSerializer.DeserializeAsync<JsonObject>(await response.Content.ReadAsStreamAsync(cancellation), this.Json, cancellation) is JsonObject json
                        && json.TryGetPropertyValue("query", out JsonObject? query)
                        && query.TryGetPropertyValue("pages", out JsonArray? pages)
                    ) {
                        foreach ( JsonObject page in pages.OfType<JsonObject>() ) {
                            if (
                                page.TryGetPropertyValue("pageid", out int pageId)
                                && page.TryGetPropertyValue("title", out string? title)
                                && page.TryGetPropertyValue("revisions", out JsonArray? revisions)
                            ) {
                                foreach ( JsonObject revision in revisions.OfType<JsonObject>() ) {
                                    if (
                                        revision.TryGetPropertyValue("slots", out JsonObject? slots)
                                        && slots.TryGetPropertyValue("main", out JsonObject? main)
                                        && main.TryGetPropertyValue("content", out string? content)
                                    ) {
                                        yield return new Page {
                                            PageId = pageId,
                                            Title = title,
                                            Content = content,
                                        };
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

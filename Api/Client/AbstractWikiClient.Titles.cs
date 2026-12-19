using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Nucleus.Wiki.Api.Objects.MediaWiki;
using TheElm.Literals;
using TheElm.Text.Json;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public async IAsyncEnumerable<string> GetAllTitlesAsync( [EnumeratorCancellation] CancellationToken cancellation = default ) {
            if ( await this.QuerySiteInfoAsync(cancellation) is not {Namespaces: {} namespaces} ) {
                yield break;
            }
            
            int[] ns = [
                ..namespaces.Keys.Select(int.Parse)
                    // Skip 'Talk:' pages
                    .Where(key => key % 2 == 0)
                    // Skip 'Translations:'
                    .Where(key => key is not (int)Namespaces.TRANSLATIONS),
            ];
            
            this.Logger.LogDebug("Getting titles in namespaces: {0s}..", ns.Join(", "));
            await foreach (
                string title in this.GetAllTitlesAsync(
                    ns,
                    cancellation
                )
            ) {
                yield return title;
            }
        }
        
        public IAsyncEnumerable<string> GetAllTitlesAsync( IEnumerable<Namespace> namespaces, CancellationToken cancellation = default )
            => this.GetAllTitlesAsync(namespaces.Select(ns => ns.Id), cancellation);
        
        public IAsyncEnumerable<string> GetAllTitlesAsync( IEnumerable<Namespaces> namespaces, CancellationToken cancellation = default )
            => this.GetAllTitlesAsync(namespaces.Select(e => (int)e), cancellation);
        
        public async IAsyncEnumerable<string> GetAllTitlesAsync( IEnumerable<int> namespaces, [EnumeratorCancellation] CancellationToken cancellation = default ) {
            foreach (
                int ns in namespaces.Order()
                    .Where(key => key >= 0)
            ) {
                string? from = null;
                
                do {
                    Dictionary<string, string> parameters = new() {
                        ["action"] = "query",
                        ["list"] = "allpages",
                        ["aplimit"] = "max",
                        ["apdir"] = "ascending",
                        ["apnamespace"] = ns.ToString(),
                    };
                    
                    if ( from is not null ) {
                        parameters["apfrom"] = from;
                    }
                    
                    using ( HttpRequestMessage request = this.ApiGet(parameters) ) {
                        while ( true ) {
                            this.Logger.LogDebug("Requesting titles in namespace {0i}..", ns);
                            using ( HttpResponseMessage response = await this.SendAsync(request, cancellation) ) {
                                if ( !response.IsSuccessStatusCode ) {
                                    this.Logger.LogWarning("Request failed with code {0i}, trying again..", (int)response.StatusCode);
                                    await Task.Delay(TimeSpan.FromSeconds(1), cancellation);
                                } else if ( await JsonSerializer.DeserializeAsync<JsonObject>(await response.Content.ReadAsStreamAsync(cancellation), this.Json, cancellation) is JsonObject json ) {
                                    from = json.TryGetPropertyValue("continue", out JsonObject? @continue)
                                           && @continue.TryGetPropertyValue("apcontinue", out string? apcontinue)
                                        ? apcontinue
                                        : null;
                                    
                                    if (
                                        json.TryGetPropertyValue("query", out JsonObject? query)
                                        && query.TryGetPropertyValue("allpages", out JsonArray? allpages)
                                    ) {
                                        foreach ( JsonObject page in allpages.OfType<JsonObject>() ) {
                                            if ( page.TryGetPropertyValue("title", out string? title) ) {
                                                yield return title;
                                            }
                                        }
                                    }
                                    
                                    // Break the while loop that retries failed requests
                                    break;
                                }
                            }
                        }
                    }
                } while ( from is not null );
            }
        }
        
        public IAsyncEnumerable<string> GetAllMainTitlesAsync( CancellationToken cancellation = default )
            => this.GetAllTitlesAsync([ 0 ], cancellation);
    }
}

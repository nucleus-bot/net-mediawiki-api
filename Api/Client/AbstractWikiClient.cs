using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TheElm.Url;

namespace Nucleus.Wiki.Api.Client {
    public abstract partial class AbstractWikiClient {
        public const int API_VERSION_FORMAT = 2;
        
        public readonly string Domain;
        public readonly string? ScriptPath;
        
        public readonly ILogger Logger;
        
        private readonly JsonSerializerOptions Json;
        
        public AbstractWikiClient( string domain ) {
            this.Domain = domain;
            this.ScriptPath = null;
            
            this.Json = new JsonSerializerOptions {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                IncludeFields = true,
                IgnoreReadOnlyFields = false,
                IgnoreReadOnlyProperties = false,
            };
        }
        
        protected HttpRequestMessage ApiGet( IDictionary<string, string> parameters )
            => this.ApiAction(HttpMethod.Get, parameters);
        
        protected HttpRequestMessage ApiPost( IDictionary<string, string> parameters )
            => this.ApiAction(HttpMethod.Post, parameters);
        
        protected HttpRequestMessage ApiPatch( IDictionary<string, string> parameters )
            => this.ApiAction(HttpMethod.Patch, parameters);
        
        protected HttpRequestMessage ApiDelete( IDictionary<string, string> parameters )
            => this.ApiAction(HttpMethod.Delete, parameters);
        
        private HttpRequestMessage ApiAction( HttpMethod method, IDictionary<string, string> parameters ) {
            parameters.TryAdd("format", "json");
            parameters.TryAdd("formatversion", AbstractWikiClient.API_VERSION_FORMAT.ToString());
            
            UriBuilder request = new UriBuilder()
                .WithScheme(Uri.UriSchemeHttps)
                .WithHost(this.Domain)
                .WithPath(this.ScriptPath, "api.php")
                .WithQuery(parameters);
            
            return this.BuildRequest(request, method);
        }
        
        protected virtual HttpRequestMessage BuildRequest( UriBuilder builder, HttpMethod? method = null ) {
            HttpRequestMessage request = builder.Request(method ?? HttpMethod.Get);
            
            request.Headers.Add("User-Agent", "AnonymousWikiBot/1.0.0");
            
            return request;
        }
        
        protected abstract Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellation );
    }
}

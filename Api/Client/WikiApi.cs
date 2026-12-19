using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Nucleus.Wiki.Api.Client {
    public sealed class WikiApi : AbstractWikiClient, IDisposable {
        private readonly HttpClient Client;
        
        public WikiApi( string domain ) : base(domain) {
            this.Client = new HttpClient();
        }
        
        /// <inheritdoc />
        protected override Task<HttpResponseMessage> SendAsync( HttpRequestMessage request, CancellationToken cancellation )
            => this.Client.SendAsync(request, cancellation);
        
        /// <inheritdoc />
        public void Dispose()
            => this.Client.Dispose();
    }
}

namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    public sealed class Page {
        public required int PageId { get; init; }
        
        public required string Title { get; init; }
        
        public required string Content { get; init; }
    }
}

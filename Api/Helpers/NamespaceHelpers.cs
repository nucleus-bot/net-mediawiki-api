using Nucleus.Wiki.Api.Objects;
using Nucleus.Wiki.Api.Objects.MediaWiki;

namespace Nucleus.Wiki.Api.Helpers {
    public static class NamespaceHelpers {
        extension ( Namespaces ns ) {
            /// <summary>
            /// If the namespace is not considered a "Talk" namespace solely for discussions about a topic
            /// </summary>
            public bool IsNonTalk()
                => (int)ns % 2 == 0;
            
            /// <summary>
            /// If the namespace is considered a "Talk" namespace solely for discussions about a topic
            /// </summary>
            public bool IsTalk()
                => (int)ns % 2 != 0;
            
            /// <summary>
            /// Get the Non-Talk namespace related to a Talk namespace
            /// </summary>
            public Namespaces GetNonTalk()
                => ns.IsNonTalk() ? ns : (Namespaces)((int)ns - 1);
            
            /// <summary>
            /// Get the Talk namespace related to a Non-Talk namespace
            /// </summary>
            public Namespaces GetTalk()
                => ns.IsTalk() ? ns : (Namespaces)((int)ns + 1);
        }
    }
}

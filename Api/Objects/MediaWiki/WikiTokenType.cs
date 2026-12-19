using System;

namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    [Flags]
    public enum WikiTokenType {
        NONE = 0,
        CREATE_ACCOUNT = 2 << 0,
        CSRF = 2 << 1,
        LOGIN = 2 << 2,
        PATROL = 2 << 3,
        ROLLBACK = 2 << 4,
        USER_RIGHTS = 2 << 5,
        WATCH = 2 << 6,
    }
}

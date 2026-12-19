using System.Text.Json.Serialization;

namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    public sealed class WikiToken {
        [JsonIgnore]
        public WikiTokenType Type { get; private set; }
        
        [JsonPropertyName("createaccounttoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CreateAccountToken {
            get;
            init => field = this.AddType(WikiTokenType.CREATE_ACCOUNT, value);
        }
        
        [JsonPropertyName("csrftoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? CsrfToken {
            get;
            init => field = this.AddType(WikiTokenType.CSRF, value);
        }
        
        [JsonPropertyName("logintoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? LoginToken {
            get;
            init => field = this.AddType(WikiTokenType.LOGIN, value);
        }
        
        [JsonPropertyName("patroltoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? PatrolToken {
            get;
            init => field = this.AddType(WikiTokenType.PATROL, value);
        }
        
        [JsonPropertyName("rollbacktoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? RollbackToken {
            get;
            init => field = this.AddType(WikiTokenType.ROLLBACK, value);
        }
        
        [JsonPropertyName("userrightstoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? UserRightsToken {
            get;
            init => field = this.AddType(WikiTokenType.USER_RIGHTS, value);
        }
        
        [JsonPropertyName("watchtoken"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? WatchToken {
            get;
            init => field = this.AddType(WikiTokenType.WATCH, value);
        }
        
        private string? AddType( WikiTokenType type, string? value ) {
            if ( value is not (null or @"+\") ) {
                this.Type |= type;
                return value;
            }
            
            return null;
        }
    }
}

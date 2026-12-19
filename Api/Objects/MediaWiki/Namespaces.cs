namespace Nucleus.Wiki.Api.Objects.MediaWiki {
    /// <summary>
    /// Predefined namespaces that exist in MediaWiki.
    /// Non-standard can still be used here by calling eg; <c>(Namespaces)999</c>
    /// </summary>
    public enum Namespaces {
        #region MediaWiki Core
        
        MEDIA = -2,
        SPECIAL = -1,
        
        MAIN = 0,
        MAIN_TALK = Namespaces.MAIN + 1,
        
        USER = 2,
        USER_TALK = Namespaces.USER + 1,
        
        PROJECT = 4,
        PROJECT_TALK = Namespaces.PROJECT + 1,
        
        FILE = 6,
        FILE_TALK = Namespaces.FILE + 1,
        
        MEDIAWIKI = 8,
        MEDIAWIKI_TALK = Namespaces.MEDIAWIKI + 1,
        
        TEMPLATE = 10,
        TEMPLATE_TALK = Namespaces.TEMPLATE + 1,
        
        HELP = 12,
        HELP_TALK = Namespaces.HELP + 1,
        
        CATEGORY = 14,
        CATEGORY_TALK = Namespaces.CATEGORY + 1,
        
        #endregion
        #region Extension:Semantic_MediaWiki
        
        RELATION = 100,
        RELATION_TALK = Namespaces.RELATION + 1,
        
        PROPERTY = 102,
        PROPERTY_TALK = Namespaces.PROPERTY + 1,
        
        TYPE = 104,
        TYPE_TALK = Namespaces.TYPE + 1,
        
        CONCEPT = 108,
        CONCEPT_TALK = Namespaces.CONCEPT + 1,
        
        SMW_SCHEMA = 112,
        SMW_SCHEMA_TALK = Namespaces.SMW_SCHEMA + 1,
        
        RULE = 114,
        RULE_TALK = Namespaces.RULE + 1,
        
        #endregion
        #region Extension:Page_Forms
        
        FORM = 106,
        FORM_TALK = Namespaces.FORM + 1,
        
        #endregion
        #region Extension:DPLforum
        
        FORUM = 110,
        FORUM_TALK = Namespaces.FORUM + 1,
        
        #endregion
        #region Extension:Widgets
        
        WIDGET = 274,
        WIDGET_TALK = Namespaces.WIDGET + 1,
        
        #endregion
        #region Extension:TimedMediaHandler
        
        TIMEDTEXT = 710,
        TIMEDTEXT_TALK = Namespaces.TIMEDTEXT + 1,
        
        #endregion
        #region Extension:Scribunto
        
        MODULE = 828,
        MODULE_TALK = Namespaces.MODULE + 1,
        
        #endregion
        #region Extension:CommentStreams
        
        COMMENTSTREAMS = 844,
        COMMENTSTREAMS_TALK = Namespaces.COMMENTSTREAMS + 1,
        
        #endregion
        #region Extension:Translate
        
        TRANSLATIONS = 1198,
        TRANSLATIONS_TALK = Namespaces.TRANSLATIONS + 1,
        
        #endregion
        #region Extension:DataMaps
        
        MAP = 2900,
        MAP_TALK = Namespaces.MAP + 1,
        
        #endregion
        #region Extension:Bucket
        
        BUCKET = 9592,
        BUCKET_TALK = Namespaces.BUCKET + 1,
        
        #endregion
    }
}

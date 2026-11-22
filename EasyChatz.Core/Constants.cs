namespace EasyChatz;

/// <summary>Names, lengths, and SignalR group names shared by every host.</summary>
public static class Constants
{
    /// <summary>Database schema for providers that support one (SQL Server and PostgreSQL).</summary>
    public const string Schema = "chatz";

    /// <summary>
    /// Prepended to every table name on providers without schemas. In MySQL a schema is a database,
    /// and SQLite has none, so the tables stay unqualified and are prefixed instead.
    /// </summary>
    public const string TablePrefix = "EasyChatz_";

    /// <summary>Kept apart from the host's <c>__EFMigrationsHistory</c> so both can share a database.</summary>
    public const string MigrationsHistoryTable = "__EasyChatzMigrationsHistory";

    /// <summary>Route prefix of the JSON API when the host does not set one.</summary>
    public const string DefaultApiPrefix = "api/easychatz";

    /// <summary>Hub path when the host does not set one.</summary>
    public const string DefaultHubPath = "/chathub";

    /// <summary>Query flag for a connection that only listens for unread changes and does not join presence.</summary>
    public const string WatchQueryName = "watch";

    /// <summary>The seeded room. The name is reserved, and the room cannot be renamed, archived, or deleted.</summary>
    public const string AnnouncementsRoomName = "Announcements";

    /// <summary>Owner of the seeded Announcements room. Not a real account.</summary>
    public const string SystemUserId = "system";

    /// <summary>Empty when <paramref name="tenantId"/> is missing. That is the single-tenant partition.</summary>
    /// <param name="tenantId">The tenant key from the host, or null.</param>
    /// <returns>The stored tenant id.</returns>
    public static string TenantKey(string? tenantId) =>
        string.IsNullOrWhiteSpace(tenantId) ? string.Empty : tenantId.Trim();

    /// <summary>The SignalR group for one person on a single-tenant host.</summary>
    /// <param name="userId">The person's id.</param>
    /// <returns>The group name, <c>user:</c> followed by the id.</returns>
    public static string UserGroup(string userId) => UserGroup(tenantId: null, userId);

    /// <summary>
    /// The SignalR group for one person. A tenant key keeps the same user id in another tenant out of this group.
    /// </summary>
    /// <param name="tenantId">The tenant key, or null for a single-tenant host.</param>
    /// <param name="userId">The person's id.</param>
    /// <returns>The group name. A tenant key is included when one was given.</returns>
    public static string UserGroup(string? tenantId, string userId)
    {
        string tenant = TenantKey(tenantId);
        return tenant.Length == 0 ? "user:" + userId : "tenant:" + tenant + ":user:" + userId;
    }

    /// <summary>
    /// The SignalR group for a room. A single-tenant host keeps the room name, which is what existing clients join.
    /// </summary>
    /// <param name="tenantId">The tenant key, or null for a single-tenant host.</param>
    /// <param name="roomName">The room name. A single-tenant host uses this as the group name.</param>
    /// <returns>The group name.</returns>
    public static string RoomGroup(string? tenantId, string roomName)
    {
        string tenant = TenantKey(tenantId);
        return tenant.Length == 0 ? roomName : "tenant:" + tenant + ":room:" + roomName;
    }

    /// <summary>The SignalR group every live connection in one tenant joins, apart from unread-only watchers.</summary>
    /// <param name="tenantId">The tenant key. Blank is the single-tenant partition.</param>
    /// <returns>The group name.</returns>
    public static string TenantGroup(string? tenantId) => "tenant:" + TenantKey(tenantId);

    /// <summary>Header a write must send. A cross-site form cannot set it, so a stolen cookie is not enough to post.</summary>
    public const string RequestHeaderName = "X-EasyChatz";

    /// <summary>The only accepted value of <see cref="RequestHeaderName"/>.</summary>
    public const string RequestHeaderValue = "1";

    /// <summary>Unqualified table names. The context applies the schema, or the prefix on MySQL and SQLite.</summary>
    public static class Tables
    {
        /// <summary>Rooms.</summary>
        public const string Rooms = "Rooms";

        /// <summary>Room messages and direct messages.</summary>
        public const string Messages = "Messages";

        /// <summary>Unread notices for direct messages and room mentions.</summary>
        public const string Notifications = "Notifications";

        /// <summary>Direct-message blocks. One row per pair.</summary>
        public const string UserBlocks = "UserBlocks";

        /// <summary>Direct-message connection requests.</summary>
        public const string Connections = "Connections";
    }

    /// <summary>Column limits. Options are clamped so a host cannot ask for a longer value than the column holds.</summary>
    public static class MaxLengths
    {
        /// <summary>Room names, in characters.</summary>
        public const int RoomName = 100;

        /// <summary>Message text and connection notes, in characters.</summary>
        public const int Message = 2000;
        /// <summary>
        /// Wide enough for a GUID. Kept to 128 so two of them fit a MySQL index: under utf8mb4 a
        /// varchar(450) pair exceeds the 3072 byte key limit.
        /// </summary>
        public const int UserId = 128;

        /// <summary>Opaque tenant key. Long enough for an integer id or a short slug.</summary>
        public const int TenantId = 64;
    }

    /// <summary>Values for the chat component's theme parameter.</summary>
    public static class Themes
    {
        /// <summary>A light surface.</summary>
        public const string Light = "light";

        /// <summary>A dark surface.</summary>
        public const string Dark = "dark";

        /// <summary>Follows the page color scheme.</summary>
        public const string Auto = "auto";

        /// <summary>Uses the host's Bootstrap colors.</summary>
        public const string Bootstrap = "bootstrap";
    }

    /// <summary>DOM events the chat component raises on its root element, for hosts that are not Blazor.</summary>
    public static class DomEvents
    {
        /// <summary>The open room or direct message changed. The detail has kind, id, and name.</summary>
        public const string Conversation = "ec-conversation";

        /// <summary>A message was sent or received.</summary>
        public const string Message = "ec-message";
    }

    /// <summary>Client method names the hub and the realtime publisher send.</summary>
    public static class HubEvents
    {
        /// <summary>A room message.</summary>
        public const string NewMessage = "newMessage";

        /// <summary>A direct message. Watch connections receive this.</summary>
        public const string NewPrivateMessage = "newPrivateMessage";

        /// <summary>A message was taken out of an open thread.</summary>
        public const string RemoveMessage = "removeChatMessage";

        /// <summary>A room was created.</summary>
        public const string AddRoom = "addChatRoom";

        /// <summary>A room was renamed.</summary>
        public const string UpdateRoom = "updateChatRoom";

        /// <summary>A room was deleted.</summary>
        public const string RemoveRoom = "removeChatRoom";

        /// <summary>Older name for a deleted room. New clients listen for <see cref="RemoveRoom"/>.</summary>
        public const string RoomDeleted = "onRoomDeleted";

        /// <summary>The caller's online list, replaced in full.</summary>
        public const string SetOnlineUsers = "setOnlineUsers";

        /// <summary>Someone came online.</summary>
        public const string AddUser = "addUser";

        /// <summary>Someone went offline.</summary>
        public const string RemoveUser = "removeUser";

        /// <summary>A direct message was rejected. The payload is the message to show.</summary>
        public const string Error = "chatError";

        /// <summary>A badge should reload. Watch connections receive this.</summary>
        public const string UnreadChanged = "unreadChanged";

        /// <summary>An author cleared their message. The payload is the deleted note.</summary>
        public const string MessageDeleted = "messageDeleted";

        /// <summary>A room was archived or restored.</summary>
        public const string ArchiveRoom = "archiveChatRoom";

        /// <summary>A direct-message block was added or removed.</summary>
        public const string UserBlockChanged = "userBlockChanged";

        /// <summary>A connection request was sent, accepted, or declined.</summary>
        public const string ConnectionChanged = "connectionChanged";
    }

    /// <summary>Names a context factory reports for the database it was built against.</summary>
    public static class DatabaseProviders
    {
        /// <summary>MySQL. Tables are prefixed because a schema is a database.</summary>
        public const string MySql = "MySql";

        /// <summary>PostgreSQL. Tables use the <c>chatz</c> schema.</summary>
        public const string Npgsql = "Npgsql";

        /// <summary>SQLite. Tables are prefixed.</summary>
        public const string Sqlite = "Sqlite";

        /// <summary>SQL Server. Tables use the <c>chatz</c> schema.</summary>
        public const string SqlServer = "SqlServer";
    }
}

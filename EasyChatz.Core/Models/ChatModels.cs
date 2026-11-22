namespace EasyChatz.Models;

/// <summary>
/// A person who can send and receive chat. The host resolves these from its own user store
/// through <see cref="Services.IChatUserDirectory"/>; EasyChatz does not keep accounts.
/// </summary>
public sealed record ChatUser(string Id, string DisplayName, bool IsAdministrator, bool CanCreateRooms);

/// <summary>A room in the current tenant.</summary>
/// <param name="Id">The room id.</param>
/// <param name="Name">The room name.</param>
/// <param name="AdminUserId">The owner. The seeded Announcements room uses the system id.</param>
/// <param name="AdminDisplayName">The owner's display name.</param>
/// <param name="IsArchived">Whether new messages are blocked. The room stays readable.</param>
public sealed record ChatRoomDto(
    int Id,
    string Name,
    string AdminUserId,
    string AdminDisplayName,
    bool IsArchived = false);

/// <summary>A room after it was renamed. Clients that joined the old name use <paramref name="PreviousName"/>.</summary>
/// <param name="Id">The room id.</param>
/// <param name="Name">The new name.</param>
/// <param name="PreviousName">The name clients were joined to.</param>
/// <param name="AdminUserId">The owner.</param>
/// <param name="AdminDisplayName">The owner's display name.</param>
public sealed record ChatRoomUpdatedDto(
    int Id,
    string Name,
    string PreviousName,
    string AdminUserId,
    string AdminDisplayName);

/// <summary>A room that was deleted, along with its messages.</summary>
/// <param name="RoomId">The room id.</param>
/// <param name="RoomName">The name it had.</param>
public sealed record ChatRoomRemovedDto(int RoomId, string RoomName);

/// <summary>
/// A stored message. Markup has already been stripped.
/// A deleted message has empty content and <paramref name="IsDeleted"/> set.
/// </summary>
/// <param name="Id">The message id.</param>
/// <param name="Content">The stored text. Empty once the author deletes it. Room mentions stay as tokens.</param>
/// <param name="Timestamp">When it was sent, in UTC.</param>
/// <param name="FromUserId">The author.</param>
/// <param name="FromDisplayName">The author's display name.</param>
/// <param name="ToRoomId">The room, or <see langword="null"/> for a direct message.</param>
/// <param name="ToRoomName">The room name, or <see langword="null"/> for a direct message.</param>
/// <param name="ToUserId">The recipient of a direct message, or <see langword="null"/> for a room message.</param>
/// <param name="IsDeleted">Whether the author cleared the text. The row stays.</param>
/// <param name="DeletedByUserId">The author, once they deleted it.</param>
/// <param name="DeletedByDisplayName">That person's display name.</param>
/// <param name="DeletedAtUtc">When it was deleted, in UTC.</param>
public sealed record ChatMessageDto(
    int Id,
    string Content,
    DateTime Timestamp,
    string FromUserId,
    string FromDisplayName,
    int? ToRoomId,
    string? ToRoomName,
    string? ToUserId,
    bool IsDeleted = false,
    string? DeletedByUserId = null,
    string? DeletedByDisplayName = null,
    DateTime? DeletedAtUtc = null);

/// <summary>A message taken out of an open thread.</summary>
/// <param name="MessageId">The message id.</param>
/// <param name="RoomId">The room, or <see langword="null"/> for a direct message.</param>
/// <param name="RoomName">The room name, or <see langword="null"/> for a direct message.</param>
/// <param name="ToUserId">The other person in a direct message, or <see langword="null"/> for a room message.</param>
/// <param name="FromUserId">The author.</param>
public sealed record ChatMessageRemovedDto(int MessageId, int? RoomId, string? RoomName, string? ToUserId, string FromUserId);

/// <summary>One person the signed-in user can open a direct message with.</summary>
/// <param name="UserId">The other person's id.</param>
/// <param name="DisplayName">Their display name, or the id when the directory has no name.</param>
/// <param name="UnreadCount">Unread direct messages from them.</param>
/// <param name="BlockedByMe">Whether the signed-in user blocked this person.</param>
/// <param name="HasBlockedMe">Whether this person blocked the signed-in user.</param>
/// <param name="Connection">Whether they can message each other yet. Accepted when connections are not required.</param>
/// <param name="Introduction">The note on a pending request. Empty once they are connected.</param>
public sealed record ChatConversationDto(
    string UserId,
    string DisplayName,
    int UnreadCount,
    bool BlockedByMe = false,
    bool HasBlockedMe = false,
    ChatConnectionStatus Connection = ChatConnectionStatus.Accepted,
    string? Introduction = null);

/// <summary>
/// Which optional actions the host has switched on. The service rejects an action that is off,
/// and the component hides it.
/// </summary>
/// <param name="AllowRoomArchive">Whether room archive is available.</param>
/// <param name="AllowUserBlocks">Whether direct-message blocks are available.</param>
/// <param name="AllowMessageDelete">Whether message delete is available.</param>
/// <param name="AllowRooms">Whether rooms are available. Direct messages stay available when this is false.</param>
/// <param name="RequireConnections">Whether a first direct message waits for the other person to accept.</param>
public sealed record ChatFeaturesDto(
    bool AllowRoomArchive,
    bool AllowUserBlocks,
    bool AllowMessageDelete,
    bool AllowRooms = true,
    bool RequireConnections = true);

/// <summary>Stored state of a connection request. Direction is separate.</summary>
public enum ChatConnectionState
{
    /// <summary>The requester is waiting for an answer.</summary>
    Pending = 0,

    /// <summary>Both people can message each other.</summary>
    Accepted = 1,

    /// <summary>The last request was declined.</summary>
    Declined = 2,
}

/// <summary>How the signed-in user stands with one other person.</summary>
public enum ChatConnectionStatus
{
    /// <summary>No request yet.</summary>
    None = 0,

    /// <summary>The signed-in user asked and is waiting.</summary>
    PendingOutgoing = 1,

    /// <summary>The other person asked and is waiting for an answer.</summary>
    PendingIncoming = 2,

    /// <summary>They can message each other.</summary>
    Accepted = 3,

    /// <summary>The last request was declined.</summary>
    Declined = 4,
}

/// <summary>A connection request changed. Both people receive it.</summary>
/// <param name="RequesterUserId">The person who asked.</param>
/// <param name="RecipientUserId">The person who was asked.</param>
/// <param name="Status">Pending, accepted, or declined. Direction is not included.</param>
/// <param name="Introduction">The note sent with the request. Empty when there was none.</param>
public sealed record ChatConnectionChangedDto(
    string RequesterUserId,
    string RecipientUserId,
    ChatConnectionState Status,
    string Introduction);

/// <summary>Asks someone to connect. <paramref name="Introduction"/> is optional.</summary>
/// <param name="Introduction">A short note. Empty asks without one.</param>
public sealed record ConnectionRequest(string? Introduction);

/// <summary>A direct-message block was added or removed. IsBlocked is false when it was removed.</summary>
/// <param name="BlockerUserId">The person who blocked.</param>
/// <param name="BlockedUserId">The person who was blocked.</param>
/// <param name="IsBlocked">Whether the block is in place.</param>
public sealed record ChatBlockChangedDto(string BlockerUserId, string BlockedUserId, bool IsBlocked);

/// <summary>
/// An unread notice that no host channel (email, push, anything else) has taken yet.
/// Direct messages and room mentions both produce one. A background job reads these across every tenant.
/// They are not exposed to the browser.
/// </summary>
/// <param name="Id">The notice id.</param>
/// <param name="MessageId">The message the notice points at.</param>
/// <param name="FromUserId">The author.</param>
/// <param name="ToUserId">The recipient.</param>
/// <param name="Content">The stored text. A room mention is still a token.</param>
/// <param name="CreatedAtUtc">When the notice was created, in UTC.</param>
/// <param name="TenantId">The tenant the message was stored in. Empty for a single-tenant host.</param>
public sealed record ChatPendingNotice(
    int Id,
    int MessageId,
    string FromUserId,
    string ToUserId,
    string Content,
    DateTime CreatedAtUtc,
    string TenantId = "");

/// <summary>A person offered in the mention suggestions while typing <c>@</c> in a room.</summary>
public sealed record ChatMentionDto(string UserId, string DisplayName);

/// <summary>Someone connected to the hub. A watch connection is not included.</summary>
/// <param name="ConnectionId">The SignalR connection.</param>
/// <param name="UserId">The person's id.</param>
/// <param name="DisplayName">The name shown in the online list.</param>
/// <param name="IsAdministrator">Whether they are an administrator.</param>
public sealed record ChatPresenceDto(string ConnectionId, string UserId, string DisplayName, bool IsAdministrator);

/// <summary>The body of a create or rename. A missing name is rejected.</summary>
/// <param name="Name">The room name. It is trimmed.</param>
public sealed record SaveRoomRequest(string? Name);

/// <summary>The body of a room message. Direct messages are sent on the hub.</summary>
/// <param name="Content">The text. Markup is stripped before it is stored.</param>
public sealed record SendMessageRequest(string? Content);

/// <summary>Raised on the page as <c>ec-conversation</c> and through <c>OnConversationChanged</c>.</summary>
public sealed record ChatConversationEvent(string Kind, string Id, string Name);

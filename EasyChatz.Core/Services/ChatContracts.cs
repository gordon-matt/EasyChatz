using EasyChatz.Models;

namespace EasyChatz.Services;

/// <summary>
/// Rooms, direct messages, and connection requests for the current tenant.
/// A caller who is not signed in is unauthorized. A page below the default size is still at least one message, and never more than the configured maximum.
/// </summary>
public interface IChatService
{
    /// <summary>The signed-in person, including whether they may create rooms.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The person, or unauthorized when nobody is signed in.</returns>
    Task<Result<ChatUser>> GetCurrentUserAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The host's switches for rooms, connections, archive, blocks, and delete.
    /// Safe to call before any of those actions, including when nobody is signed in.
    /// </summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The switches that are on.</returns>
    Task<Result<ChatFeaturesDto>> GetFeaturesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Every room in the current tenant, Announcements first and then by name. Archived rooms are included, with the flag set.
    /// When rooms are turned off, the list is empty.
    /// </summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The rooms. The first call also creates the Announcements room when it is missing.</returns>
    Task<Result<IReadOnlyList<ChatRoomDto>>> GetRoomsAsync(CancellationToken cancellationToken = default);

    /// <summary>One room. An unknown room is not found. When rooms are turned off, the call is forbidden.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The room, or not found or forbidden.</returns>
    Task<Result<ChatRoomDto>> GetRoomAsync(int roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a room. The signed-in person becomes its owner.
    /// The name is required, unique in the tenant ignoring case, and cannot be the Announcements name.
    /// A caller who may not create rooms is forbidden.
    /// </summary>
    /// <param name="name">The room name. It is trimmed.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The room, or invalid, conflict, forbidden, or unauthorized.</returns>
    Task<Result<ChatRoomDto>> CreateRoomAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Renames a room. Only the owner can rename it, and Announcements cannot be renamed.
    /// A name already used by another room is a conflict.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="name">The new name. It is trimmed.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The old and new names, or invalid, conflict, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatRoomUpdatedDto>> UpdateRoomAsync(int roomId, string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a room and its messages. The owner or an administrator can delete it. Announcements cannot be deleted.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the delete.</param>
    /// <returns>The room that was removed, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatRoomRemovedDto>> DeleteRoomAsync(int roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Hides the room and stops new messages. The owner or an administrator can do this, and can undo it.
    /// Announcements cannot be archived. Archiving that the host has turned off is forbidden. Doing it again succeeds.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    /// <returns>The room, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatRoomDto>> ArchiveRoomAsync(int roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Puts an archived room back. The same people who can archive it can restore it. Restoring a room that is already open succeeds.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the change.</param>
    /// <returns>The room, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatRoomDto>> UnarchiveRoomAsync(int roomId, CancellationToken cancellationToken = default);

    /// <summary>
    /// One page of messages in a room, oldest first. <paramref name="beforeId"/> returns messages older than that id.
    /// The page size falls back to the configured default and is clamped to the configured maximum.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="take">How many messages. <see langword="null"/> uses the default page size.</param>
    /// <param name="beforeId">The newest id to exclude. <see langword="null"/> starts at the latest messages.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The page, or not found or forbidden.</returns>
    Task<Result<IReadOnlyList<ChatMessageDto>>> GetRoomMessagesAsync(int roomId, int? take = null, int? beforeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Posts in a room. Markup is stripped, and a mention is kept only for a person the directory can find.
    /// Only an administrator can post in Announcements. An archived room rejects new messages when archive is switched on.
    /// An empty message, or one longer than the configured maximum, is invalid.
    /// </summary>
    /// <param name="roomId">The room.</param>
    /// <param name="content">The text the author typed.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The stored message, or invalid, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatMessageDto>> SendRoomMessageAsync(int roomId, string content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Direct conversations for the signed-in person. When connections are required, declined requests are left out.
    /// When they are not, the list is people who have already exchanged a message, plus anyone who has blocked the caller.
    /// </summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The conversations, or unauthorized.</returns>
    Task<Result<IReadOnlyList<ChatConversationDto>>> GetConversationsAsync(CancellationToken cancellationToken = default);

    /// <summary>One direct conversation. A person the directory cannot find is not found.</summary>
    /// <param name="userId">The other person's id.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The conversation, or not found or unauthorized.</returns>
    Task<Result<ChatConversationDto>> GetConversationAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// One page of direct messages between the signed-in person and <paramref name="otherUserId"/>, oldest first.
    /// <paramref name="beforeId"/> returns messages older than that id.
    /// </summary>
    /// <param name="otherUserId">The other person's id.</param>
    /// <param name="take">How many messages. <see langword="null"/> uses the default page size.</param>
    /// <param name="beforeId">The newest id to exclude. <see langword="null"/> starts at the latest messages.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The page, or unauthorized.</returns>
    Task<Result<IReadOnlyList<ChatMessageDto>>> GetPrivateMessagesAsync(string otherUserId, int? take = null, int? beforeId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends a direct message. Markup is stripped, and mention tokens are flattened to plain text.
    /// Messaging yourself is invalid. A person the directory cannot find is not found.
    /// A block, or a connection that has not been accepted, is forbidden. The HTTP API does not expose this method; the hub does.
    /// </summary>
    /// <param name="toUserId">The recipient.</param>
    /// <param name="content">The text the author typed.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The stored message, or invalid, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatMessageDto>> SendPrivateMessageAsync(string toUserId, string content, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stops <paramref name="userId"/> from sending direct messages to the signed-in user.
    /// Blocking that the host has turned off is forbidden. Blocking yourself is invalid. Blocking someone who is already blocked succeeds.
    /// </summary>
    /// <param name="userId">The person to block.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The conversation, or invalid, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatConversationDto>> BlockUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Lets <paramref name="userId"/> send direct messages again. Unblocking someone who is not blocked succeeds.</summary>
    /// <param name="userId">The person to unblock.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The conversation, or invalid, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatConversationDto>> UnblockUserAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clears the author's own message and keeps a note of who deleted it and when.
    /// Deleting that the host has turned off is forbidden. Someone else's message is forbidden. Deleting a message that is already deleted succeeds.
    /// </summary>
    /// <param name="messageId">The message.</param>
    /// <param name="cancellationToken">Cancels the delete.</param>
    /// <returns>The message with its text cleared, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatMessageDto>> DeleteMessageAsync(int messageId, CancellationToken cancellationToken = default);

    /// <summary>
    /// People matching <paramref name="term"/> who can be mentioned in a room. The signed-in user is left out.
    /// <paramref name="take"/> is clamped from 1 to 20.
    /// </summary>
    /// <param name="term">Text to match. Blank matches the directory's own search.</param>
    /// <param name="take">How many people to return. The default is 8.</param>
    /// <param name="cancellationToken">Cancels the search.</param>
    /// <returns>The people, or unauthorized.</returns>
    Task<Result<IReadOnlyList<ChatMentionDto>>> SearchMentionsAsync(string? term, int take = 8, CancellationToken cancellationToken = default);

    /// <summary>
    /// People the compose list may offer. When connections are required, only accepted connections are returned.
    /// When they are not, this is the same search as mentions. <paramref name="take"/> is clamped from 1 to 20.
    /// </summary>
    /// <param name="term">Text matched against the display name, ignoring case, once connections are required.</param>
    /// <param name="take">How many people to return. The default is 8.</param>
    /// <param name="cancellationToken">Cancels the search.</param>
    /// <returns>The people, or unauthorized.</returns>
    Task<Result<IReadOnlyList<ChatMentionDto>>> SearchPeopleAsync(string? term, int take = 8, CancellationToken cancellationToken = default);

    /// <summary>
    /// Asks <paramref name="userId"/> to connect. A note is optional and is cleaned like a message.
    /// Asking again after a decline replaces the old request. Asking someone who already accepted, or who is waiting on the caller, succeeds and changes nothing.
    /// Connection requests that the host has turned off are forbidden.
    /// </summary>
    /// <param name="userId">The person to ask.</param>
    /// <param name="introduction">A short note. Blank asks without one.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The conversation, or invalid, not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatConversationDto>> RequestConnectionAsync(string userId, string? introduction, CancellationToken cancellationToken = default);

    /// <summary>
    /// Accepts a pending request from <paramref name="userId"/>. A note on that request becomes the first direct message.
    /// There is no pending request when the caller is not the recipient.
    /// </summary>
    /// <param name="userId">The person who asked.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The conversation, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatConversationDto>> AcceptConnectionAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>Declines a pending request from <paramref name="userId"/>. The caller has to be the recipient.</summary>
    /// <param name="userId">The person who asked.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>The conversation, or not found, forbidden, or unauthorized.</returns>
    Task<Result<ChatConversationDto>> DeclineConnectionAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>User ids the signed-in person has accepted. Empty when connections are not required.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The ids, or unauthorized.</returns>
    Task<Result<IReadOnlyList<string>>> GetConnectedUserIdsAsync(CancellationToken cancellationToken = default);

    /// <summary>Pending requests waiting for the signed-in person. Zero when connections are not required.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The count, or unauthorized.</returns>
    Task<Result<int>> CountIncomingRequestsAsync(CancellationToken cancellationToken = default);
}

/// <summary>Unread direct messages and room mentions for the signed-in person.</summary>
public interface IChatNotificationService
{
    /// <summary>Stores an unread notice for one recipient. Direct messages and room mentions both use this.</summary>
    /// <param name="chatMessageId">The message the notice points at.</param>
    /// <param name="fromUserId">The author.</param>
    /// <param name="toUserId">The recipient.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>A task that completes once the notice is stored.</returns>
    Task CreateAsync(int chatMessageId, string fromUserId, string toUserId, CancellationToken cancellationToken = default);

    /// <summary>Unread direct messages, grouped by sender. Room mentions are left out.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>One row per sender, or unauthorized.</returns>
    Task<Result<IReadOnlyList<ChatConversationDto>>> GetUnreadAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks the signed-in person's unread direct messages from <paramref name="fromUserId"/> as read, and tells their badges.
    /// Room mentions are left alone. A sender who has nothing unread succeeds.
    /// </summary>
    /// <param name="fromUserId">The sender. Blank is invalid.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>Success, or invalid or unauthorized.</returns>
    Task<Result> MarkReadAsync(string fromUserId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Unread notices for a layout badge. The default counts direct messages.
    /// The built-in service also counts room mentions.
    /// </summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The count, or unauthorized.</returns>
    Task<Result<int>> CountUnreadAsync(CancellationToken cancellationToken = default)
    {
        return CountDirectAsync(cancellationToken);

        async Task<Result<int>> CountDirectAsync(CancellationToken token)
        {
            var unread = await GetUnreadAsync(token);
            return unread.IsSuccess
                ? Result<int>.Success(unread.Value?.Sum(item => item.UnreadCount) ?? 0)
                : unread.To<int>();
        }
    }

    /// <summary>Clears mention notices once the user opens that room. Direct messages are left alone. A room with none succeeds.</summary>
    /// <param name="roomId">The room.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>Success, or unauthorized. The default does nothing.</returns>
    Task<Result> MarkRoomReadAsync(int roomId, CancellationToken cancellationToken = default) =>
        Task.FromResult(Result.Success());

    /// <summary>Unread mention counts keyed by room, so a room list can show where they happened. An empty dictionary means none.</summary>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The counts, or unauthorized. The default is an empty dictionary.</returns>
    Task<Result<IReadOnlyDictionary<int, int>>> GetUnreadRoomMentionsAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult(Result<IReadOnlyDictionary<int, int>>.Success(new Dictionary<int, int>()));
}

/// <summary>
/// Unread notices waiting for a host-owned channel, including room mentions.
/// Call this from a trusted background job, not from a page: it can see every recipient.
/// </summary>
public interface IChatDeliveryQueue
{
    /// <summary>
    /// Notices that are still unread, have not been handed to a host channel, and were created at or before <paramref name="createdBeforeUtc"/>.
    /// The list is not limited to the current tenant.
    /// </summary>
    /// <param name="createdBeforeUtc">The cutoff, in UTC. A time in the future takes everything that is waiting.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The notices, oldest first. A notice whose message row is gone is omitted.</returns>
    Task<IReadOnlyList<ChatPendingNotice>> ListPendingAsync(DateTime createdBeforeUtc, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sets <c>DeliveredAtUtc</c> on the given notices. It does not mark them read, so the badge stays until the recipient opens the conversation.
    /// An empty list does nothing.
    /// </summary>
    /// <param name="noticeIds">The notice ids. Non-positive ids are ignored.</param>
    /// <param name="cancellationToken">Cancels the save.</param>
    /// <returns>A task that completes once the notices are marked.</returns>
    Task MarkDeliveredAsync(IReadOnlyCollection<int> noticeIds, CancellationToken cancellationToken = default);
}

/// <summary>The host's user store. EasyChatz never authenticates; it only asks who someone is.</summary>
public interface IChatUserDirectory
{
    /// <summary>One person, or <see langword="null"/> when the host has no such account.</summary>
    /// <param name="userId">The host's user id.</param>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The person, or <see langword="null"/>.</returns>
    Task<ChatUser?> FindAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>The people among <paramref name="userIds"/> that the host knows. Unknown ids are omitted.</summary>
    /// <param name="userIds">Host user ids.</param>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The people, keyed by id.</returns>
    Task<IReadOnlyDictionary<string, ChatUser>> FindManyAsync(IEnumerable<string> userIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// People whose name contains <paramref name="term"/>, for <c>@</c> mentions. Hosts that do not
    /// implement this get no suggestions, and mentions stay switched off.
    /// </summary>
    Task<IReadOnlyList<ChatUser>> SearchAsync(string term, int take, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<ChatUser>>([]);
}

/// <summary>The signed-in user for the current request or Blazor circuit.</summary>
public interface IChatCurrentUser
{
    /// <summary>The signed-in person, or <see langword="null"/> when nobody is signed in.</summary>
    /// <param name="cancellationToken">Cancels the lookup.</param>
    /// <returns>The person, or <see langword="null"/>.</returns>
    Task<ChatUser?> GetAsync(CancellationToken cancellationToken = default);
}

/// <summary>Pushes chat changes to connected browsers. The ASP.NET Core host implements this with SignalR.</summary>
public interface IChatRealtime
{
    /// <summary>Broadcasts a room message to the clients who have that room open.</summary>
    /// <param name="message">The stored message.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishRoomMessageAsync(ChatMessageDto message, CancellationToken cancellationToken = default);

    /// <summary>Delivers a direct message to the sender and the recipient.</summary>
    /// <param name="message">The stored message.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishPrivateMessageAsync(ChatMessageDto message, CancellationToken cancellationToken = default);

    /// <summary>Tells open threads that a message was removed.</summary>
    /// <param name="message">Which message, and which room or person it belonged to.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishMessageRemovedAsync(ChatMessageRemovedDto message, CancellationToken cancellationToken = default);

    /// <summary>Tells clients that a room was created.</summary>
    /// <param name="room">The new room.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishRoomAddedAsync(ChatRoomDto room, CancellationToken cancellationToken = default);

    /// <summary>Tells clients that a room was renamed.</summary>
    /// <param name="room">The old and new names.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishRoomUpdatedAsync(ChatRoomUpdatedDto room, CancellationToken cancellationToken = default);

    /// <summary>Tells clients that a room was deleted.</summary>
    /// <param name="room">The room that was removed.</param>
    /// <param name="cancellationToken">Cancels the broadcast.</param>
    /// <returns>A task that completes once the broadcast is sent.</returns>
    Task PublishRoomRemovedAsync(ChatRoomRemovedDto room, CancellationToken cancellationToken = default);

    /// <summary>Tells layout badges that <paramref name="userId"/>'s unread count changed.</summary>
    Task PublishUnreadChangedAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Delivers a room message to people who were mentioned, including when they do not have that room open.
    /// </summary>
    Task PublishMentionAsync(ChatMessageDto message, IReadOnlyCollection<string> userIds, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <summary>Replaces a message in open threads with the deleted note, instead of removing the row.</summary>
    Task PublishMessageDeletedAsync(ChatMessageDto message, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <summary>Tells every client that a room was archived or restored.</summary>
    Task PublishRoomArchivedAsync(ChatRoomDto room, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <summary>Tells both people that a direct-message block was added or removed.</summary>
    Task PublishUserBlockChangedAsync(ChatBlockChangedDto change, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;

    /// <summary>Tells both people that a connection request changed.</summary>
    Task PublishConnectionChangedAsync(ChatConnectionChangedDto change, CancellationToken cancellationToken = default) =>
        Task.CompletedTask;
}

namespace EasyChatz;

/// <summary>Paths relative to <see cref="Constants.DefaultApiPrefix"/>.</summary>
public static class ApiRoutes
{
    /// <summary>The signed-in person.</summary>
    public const string Me = "me";

    /// <summary>The room list, and the route that creates a room.</summary>
    public const string Rooms = "rooms";

    /// <summary>One room. <c>roomId</c> is an integer.</summary>
    public const string Room = "rooms/{roomId:int}";

    /// <summary>Messages in one room.</summary>
    public const string RoomMessages = "rooms/{roomId:int}/messages";

    /// <summary>The signed-in person's direct conversations.</summary>
    public const string Conversations = "conversations";

    /// <summary>One direct conversation. <c>userId</c> is the other person's id.</summary>
    public const string Conversation = "conversations/{userId}";

    /// <summary>Messages in one direct conversation.</summary>
    public const string ConversationMessages = "conversations/{userId}/messages";

    /// <summary>One message, used when the author deletes it.</summary>
    public const string Message = "messages/{messageId:int}";

    /// <summary>People who can be mentioned in a room.</summary>
    public const string Mentions = "mentions";

    /// <summary>Which optional actions the host has switched on.</summary>
    public const string Features = "features";

    /// <summary>Archive or restore one room.</summary>
    public const string RoomArchive = "rooms/{roomId:int}/archive";

    /// <summary>Block or unblock one person.</summary>
    public const string ConversationBlock = "conversations/{userId}/block";

    /// <summary>Unread direct messages, grouped by sender.</summary>
    public const string Notifications = "notifications";

    /// <summary>Marks one sender's direct messages read. <c>fromUserId</c> is that sender.</summary>
    public const string NotificationRead = "notifications/{fromUserId}/read";
}

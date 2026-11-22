namespace EasyChatz.Services;

/// <summary>
/// Host settings, bound from the <c>EasyChatz</c> configuration section.
/// Lengths are clamped to the column limits when they are used, so a larger value cannot be stored.
/// </summary>
public sealed class EasyChatzOptions
{
    /// <summary>Configuration section these options bind from.</summary>
    public const string SectionName = "EasyChatz";

    /// <summary>Apply migrations when the host starts. Turn this off when a deployment pipeline owns the schema.</summary>
    public bool AutoMigrate { get; set; } = true;

    /// <summary>Route prefix of the JSON API, without a leading slash. The default is <c>api/easychatz</c>.</summary>
    public string ApiPrefix { get; set; } = Constants.DefaultApiPrefix;

    /// <summary>Hub path, with or without a leading slash. The default is <c>/chathub</c>.</summary>
    public string HubPath { get; set; } = Constants.DefaultHubPath;

    /// <summary>
    /// When set, people can use rooms, including the seeded announcements room.
    /// Turn this off for a host that only wants direct messages. Existing rooms stay stored and are hidden.
    /// </summary>
    public bool AllowRooms { get; set; } = true;

    /// <summary>
    /// When set, a direct message to someone new is a connection request. They can accept or decline.
    /// Until they accept, neither person sees the other as online, and the compose list stays limited
    /// to people who already accepted. Turn this off for a private site where anyone may message anyone.
    /// </summary>
    public bool RequireConnections { get; set; } = true;

    /// <summary>
    /// Name of the seeded room. It is reserved: a host cannot create, rename, archive, or delete a room with this name.
    /// Only an administrator can post in it. The default is Announcements.
    /// </summary>
    public string AnnouncementsRoomName { get; set; } = Constants.AnnouncementsRoomName;

    /// <summary>
    /// Name shown for the seeded Announcements room ("Started by …"). The host sets this to its own name.
    /// </summary>
    public string SystemDisplayName { get; set; } = "EasyChatz";

    /// <summary>
    /// Longest message the service will store, after markup is stripped.
    /// Values outside 1 to <see cref="Constants.MaxLengths.Message"/> are clamped. The default is 2000.
    /// </summary>
    public int MaxMessageLength { get; set; } = Constants.MaxLengths.Message;

    /// <summary>
    /// Longest room name the service will store.
    /// Values outside 1 to <see cref="Constants.MaxLengths.RoomName"/> are clamped. The default is 100.
    /// </summary>
    public int MaxRoomNameLength { get; set; } = Constants.MaxLengths.RoomName;

    /// <summary>
    /// Page size when a caller omits one. When it is used, a value below 1 becomes 1 and a value above
    /// <see cref="MaxPageSize"/> is cut. The default is 50.
    /// </summary>
    public int DefaultPageSize { get; set; } = 50;

    /// <summary>Largest page a caller can ask for. A larger take is cut to this, and a value below 1 is treated as 1. The default is 200.</summary>
    public int MaxPageSize { get; set; } = 200;

    /// <summary>
    /// When set, a room's owner or an administrator can archive it. Archived rooms stay readable,
    /// accept no new messages, and stay out of the room list until someone asks to see them.
    /// </summary>
    public bool AllowRoomArchive { get; set; } = true;

    /// <summary>
    /// When set, a person can stop another person from sending them direct messages, and can undo that later.
    /// Room messages are not affected. Turning this off also stops existing blocks from being enforced.
    /// </summary>
    public bool AllowUserBlocks { get; set; } = true;

    /// <summary>
    /// When set, the author of a message can delete it. The thread keeps a note of who deleted it and when,
    /// including for messages deleted before this was turned off.
    /// </summary>
    public bool AllowMessageDelete { get; set; } = true;
}

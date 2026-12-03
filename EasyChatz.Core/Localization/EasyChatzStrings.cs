namespace EasyChatz.Localization;

/// <summary>Catalog keys for EasyChatz. Each value starts with <c>EasyChatz/</c>.</summary>
public static class EasyChatzStrings
{
    /// <summary>The prefix on every catalog key. The value is <c>EasyChatz/</c>.</summary>
    public const string Prefix = "EasyChatz/";

    /// <summary>Keys for common text.</summary>
    public static class Common
    {
        /// <summary>Catalog key <c>EasyChatz/Common.Chat</c>.</summary>
        public const string Chat = Prefix + "Common.Chat";

        /// <summary>Catalog key <c>EasyChatz/Common.Save</c>.</summary>
        public const string Save = Prefix + "Common.Save";

        /// <summary>Catalog key <c>EasyChatz/Common.Cancel</c>.</summary>
        public const string Cancel = Prefix + "Common.Cancel";

        /// <summary>Catalog key <c>EasyChatz/Common.Delete</c>.</summary>
        public const string Delete = Prefix + "Common.Delete";

        /// <summary>Catalog key <c>EasyChatz/Common.Create</c>.</summary>
        public const string Create = Prefix + "Common.Create";

        /// <summary>Catalog key <c>EasyChatz/Common.Close</c>.</summary>
        public const string Close = Prefix + "Common.Close";

        /// <summary>Catalog key <c>EasyChatz/Common.Send</c>.</summary>
        public const string Send = Prefix + "Common.Send";

        /// <summary>Catalog key <c>EasyChatz/Common.Accept</c>.</summary>
        public const string Accept = Prefix + "Common.Accept";

        /// <summary>Catalog key <c>EasyChatz/Common.Decline</c>.</summary>
        public const string Decline = Prefix + "Common.Decline";

        /// <summary>Catalog key <c>EasyChatz/Common.Filter</c>.</summary>
        public const string Filter = Prefix + "Common.Filter";

        /// <summary>Catalog key <c>EasyChatz/Common.FilterConversations</c>.</summary>
        public const string FilterConversations = Prefix + "Common.FilterConversations";

        /// <summary>Catalog key <c>EasyChatz/Common.Online</c>.</summary>
        public const string Online = Prefix + "Common.Online";

        /// <summary>Catalog key <c>EasyChatz/Common.Offline</c>.</summary>
        public const string Offline = Prefix + "Common.Offline";

        /// <summary>Catalog key <c>EasyChatz/Common.Message</c>.</summary>
        public const string Message = Prefix + "Common.Message";

        /// <summary>Catalog key <c>EasyChatz/Common.Messages</c>.</summary>
        public const string Messages = Prefix + "Common.Messages";

        /// <summary>Catalog key <c>EasyChatz/Common.Rooms</c>.</summary>
        public const string Rooms = Prefix + "Common.Rooms";

        /// <summary>Catalog key <c>EasyChatz/Common.Name</c>.</summary>
        public const string Name = Prefix + "Common.Name";

        /// <summary>Catalog key <c>EasyChatz/Common.Open</c>.</summary>
        public const string Open = Prefix + "Common.Open";

        /// <summary>Catalog key <c>EasyChatz/Common.Archive</c>.</summary>
        public const string Archive = Prefix + "Common.Archive";

        /// <summary>Catalog key <c>EasyChatz/Common.Block</c>.</summary>
        public const string Block = Prefix + "Common.Block";

        /// <summary>Catalog key <c>EasyChatz/Common.Unblock</c>.</summary>
        public const string Unblock = Prefix + "Common.Unblock";

        /// <summary>Catalog key <c>EasyChatz/Common.Someone</c>.</summary>
        public const string Someone = Prefix + "Common.Someone";
    }

    /// <summary>Keys for chrome text.</summary>
    public static class Chrome
    {
        /// <summary>Catalog key <c>EasyChatz/Chrome.SignInTitle</c>.</summary>
        public const string SignInTitle = Prefix + "Chrome.SignInTitle";

        /// <summary>Catalog key <c>EasyChatz/Chrome.SignInBody</c>.</summary>
        public const string SignInBody = Prefix + "Chrome.SignInBody";

        /// <summary>Catalog key <c>EasyChatz/Chrome.PeopleOnline</c>.</summary>
        public const string PeopleOnline = Prefix + "Chrome.PeopleOnline";

        /// <summary>Catalog key <c>EasyChatz/Chrome.HideArchived</c>.</summary>
        public const string HideArchived = Prefix + "Chrome.HideArchived";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ShowArchived</c>.</summary>
        public const string ShowArchived = Prefix + "Chrome.ShowArchived";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NewMessage</c>.</summary>
        public const string NewMessage = Prefix + "Chrome.NewMessage";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NewRoom</c>.</summary>
        public const string NewRoom = Prefix + "Chrome.NewRoom";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NoRoomsYet</c>.</summary>
        public const string NoRoomsYet = Prefix + "Chrome.NoRoomsYet";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NoRoomsMatch</c>.</summary>
        public const string NoRoomsMatch = Prefix + "Chrome.NoRoomsMatch";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Archived</c>.</summary>
        public const string Archived = Prefix + "Chrome.Archived";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Mentioned</c>.</summary>
        public const string Mentioned = Prefix + "Chrome.Mentioned";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Requests</c>.</summary>
        public const string Requests = Prefix + "Chrome.Requests";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WantsToConnect</c>.</summary>
        public const string WantsToConnect = Prefix + "Chrome.WantsToConnect";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DirectMessages</c>.</summary>
        public const string DirectMessages = Prefix + "Chrome.DirectMessages";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NoDirectYet</c>.</summary>
        public const string NoDirectYet = Prefix + "Chrome.NoDirectYet";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NoMessagesYet</c>.</summary>
        public const string NoMessagesYet = Prefix + "Chrome.NoMessagesYet";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WaitingAccept</c>.</summary>
        public const string WaitingAccept = Prefix + "Chrome.WaitingAccept";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Blocked</c>.</summary>
        public const string Blocked = Prefix + "Chrome.Blocked";

        /// <summary>Catalog key <c>EasyChatz/Chrome.CantMessage</c>.</summary>
        public const string CantMessage = Prefix + "Chrome.CantMessage";

        /// <summary>Catalog key <c>EasyChatz/Chrome.PickConversation</c>.</summary>
        public const string PickConversation = Prefix + "Chrome.PickConversation";

        /// <summary>Catalog key <c>EasyChatz/Chrome.PickWithRooms</c>.</summary>
        public const string PickWithRooms = Prefix + "Chrome.PickWithRooms";

        /// <summary>Catalog key <c>EasyChatz/Chrome.PickDirectOnly</c>.</summary>
        public const string PickDirectOnly = Prefix + "Chrome.PickDirectOnly";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DirectMessage</c>.</summary>
        public const string DirectMessage = Prefix + "Chrome.DirectMessage";

        /// <summary>Catalog key <c>EasyChatz/Chrome.RestoreRoom</c>.</summary>
        public const string RestoreRoom = Prefix + "Chrome.RestoreRoom";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ArchiveRoom</c>.</summary>
        public const string ArchiveRoom = Prefix + "Chrome.ArchiveRoom";

        /// <summary>Catalog key <c>EasyChatz/Chrome.RenameRoom</c>.</summary>
        public const string RenameRoom = Prefix + "Chrome.RenameRoom";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeleteRoom</c>.</summary>
        public const string DeleteRoom = Prefix + "Chrome.DeleteRoom";

        /// <summary>Catalog key <c>EasyChatz/Chrome.LoadingEarlier</c>.</summary>
        public const string LoadingEarlier = Prefix + "Chrome.LoadingEarlier";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeleteMessage</c>.</summary>
        public const string DeleteMessage = Prefix + "Chrome.DeleteMessage";

        /// <summary>Catalog key <c>EasyChatz/Chrome.BlockedNote</c>.</summary>
        public const string BlockedNote = Prefix + "Chrome.BlockedNote";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WantsNamed</c>.</summary>
        public const string WantsNamed = Prefix + "Chrome.WantsNamed";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WaitingNamed</c>.</summary>
        public const string WaitingNamed = Prefix + "Chrome.WaitingNamed";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WriteRequest</c>.</summary>
        public const string WriteRequest = Prefix + "Chrome.WriteRequest";

        /// <summary>Catalog key <c>EasyChatz/Chrome.WriteMessage</c>.</summary>
        public const string WriteMessage = Prefix + "Chrome.WriteMessage";

        /// <summary>Catalog key <c>EasyChatz/Chrome.MessageLabel</c>.</summary>
        public const string MessageLabel = Prefix + "Chrome.MessageLabel";

        /// <summary>Catalog key <c>EasyChatz/Chrome.OnlineNow</c>.</summary>
        public const string OnlineNow = Prefix + "Chrome.OnlineNow";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NobodyHere</c>.</summary>
        public const string NobodyHere = Prefix + "Chrome.NobodyHere";

        /// <summary>Catalog key <c>EasyChatz/Chrome.NoMembers</c>.</summary>
        public const string NoMembers = Prefix + "Chrome.NoMembers";

        /// <summary>Catalog key <c>EasyChatz/Chrome.RoomName</c>.</summary>
        public const string RoomName = Prefix + "Chrome.RoomName";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ArchiveTitle</c>.</summary>
        public const string ArchiveTitle = Prefix + "Chrome.ArchiveTitle";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ArchiveBody</c>.</summary>
        public const string ArchiveBody = Prefix + "Chrome.ArchiveBody";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeleteTitle</c>.</summary>
        public const string DeleteTitle = Prefix + "Chrome.DeleteTitle";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeleteBody</c>.</summary>
        public const string DeleteBody = Prefix + "Chrome.DeleteBody";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Connecting</c>.</summary>
        public const string Connecting = Prefix + "Chrome.Connecting";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ArchivedReadOnly</c>.</summary>
        public const string ArchivedReadOnly = Prefix + "Chrome.ArchivedReadOnly";

        /// <summary>Catalog key <c>EasyChatz/Chrome.CantMessagePerson</c>.</summary>
        public const string CantMessagePerson = Prefix + "Chrome.CantMessagePerson";

        /// <summary>Catalog key <c>EasyChatz/Chrome.OnlyAdminPosts</c>.</summary>
        public const string OnlyAdminPosts = Prefix + "Chrome.OnlyAdminPosts";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ChooseFirst</c>.</summary>
        public const string ChooseFirst = Prefix + "Chrome.ChooseFirst";

        /// <summary>Catalog key <c>EasyChatz/Chrome.SendFailed</c>.</summary>
        public const string SendFailed = Prefix + "Chrome.SendFailed";

        /// <summary>Catalog key <c>EasyChatz/Chrome.SomethingWrong</c>.</summary>
        public const string SomethingWrong = Prefix + "Chrome.SomethingWrong";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeletedBy</c>.</summary>
        public const string DeletedBy = Prefix + "Chrome.DeletedBy";

        /// <summary>Catalog key <c>EasyChatz/Chrome.DeletedByAt</c>.</summary>
        public const string DeletedByAt = Prefix + "Chrome.DeletedByAt";

        /// <summary>Catalog key <c>EasyChatz/Chrome.ArchivedStarted</c>.</summary>
        public const string ArchivedStarted = Prefix + "Chrome.ArchivedStarted";

        /// <summary>Catalog key <c>EasyChatz/Chrome.StartedBy</c>.</summary>
        public const string StartedBy = Prefix + "Chrome.StartedBy";

        /// <summary>Catalog key <c>EasyChatz/Chrome.Unread</c>.</summary>
        public const string Unread = Prefix + "Chrome.Unread";
    }

    /// <summary>Keys for errors text.</summary>
    public static class Errors
    {
        /// <summary>Catalog key <c>EasyChatz/Errors.SignIn</c>.</summary>
        public const string SignIn = Prefix + "Errors.SignIn";

        /// <summary>Catalog key <c>EasyChatz/Errors.RoomMissing</c>.</summary>
        public const string RoomMissing = Prefix + "Errors.RoomMissing";

        /// <summary>Catalog key <c>EasyChatz/Errors.CantCreateRooms</c>.</summary>
        public const string CantCreateRooms = Prefix + "Errors.CantCreateRooms";

        /// <summary>Catalog key <c>EasyChatz/Errors.AnnouncementsRename</c>.</summary>
        public const string AnnouncementsRename = Prefix + "Errors.AnnouncementsRename";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyOwnerRename</c>.</summary>
        public const string OnlyOwnerRename = Prefix + "Errors.OnlyOwnerRename";

        /// <summary>Catalog key <c>EasyChatz/Errors.AnnouncementsDelete</c>.</summary>
        public const string AnnouncementsDelete = Prefix + "Errors.AnnouncementsDelete";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyOwnerDelete</c>.</summary>
        public const string OnlyOwnerDelete = Prefix + "Errors.OnlyOwnerDelete";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyAdminPost</c>.</summary>
        public const string OnlyAdminPost = Prefix + "Errors.OnlyAdminPost";

        /// <summary>Catalog key <c>EasyChatz/Errors.RoomArchived</c>.</summary>
        public const string RoomArchived = Prefix + "Errors.RoomArchived";

        /// <summary>Catalog key <c>EasyChatz/Errors.PersonMissing</c>.</summary>
        public const string PersonMissing = Prefix + "Errors.PersonMissing";

        /// <summary>Catalog key <c>EasyChatz/Errors.ChooseSomeone</c>.</summary>
        public const string ChooseSomeone = Prefix + "Errors.ChooseSomeone";

        /// <summary>Catalog key <c>EasyChatz/Errors.CantMessageSelf</c>.</summary>
        public const string CantMessageSelf = Prefix + "Errors.CantMessageSelf";

        /// <summary>Catalog key <c>EasyChatz/Errors.CantMessagePerson</c>.</summary>
        public const string CantMessagePerson = Prefix + "Errors.CantMessagePerson";

        /// <summary>Catalog key <c>EasyChatz/Errors.NotConnectedYet</c>.</summary>
        public const string NotConnectedYet = Prefix + "Errors.NotConnectedYet";

        /// <summary>Catalog key <c>EasyChatz/Errors.DeletesOff</c>.</summary>
        public const string DeletesOff = Prefix + "Errors.DeletesOff";

        /// <summary>Catalog key <c>EasyChatz/Errors.MessageMissing</c>.</summary>
        public const string MessageMissing = Prefix + "Errors.MessageMissing";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyOwnMessages</c>.</summary>
        public const string OnlyOwnMessages = Prefix + "Errors.OnlyOwnMessages";

        /// <summary>Catalog key <c>EasyChatz/Errors.ArchiveOff</c>.</summary>
        public const string ArchiveOff = Prefix + "Errors.ArchiveOff";

        /// <summary>Catalog key <c>EasyChatz/Errors.AnnouncementsArchive</c>.</summary>
        public const string AnnouncementsArchive = Prefix + "Errors.AnnouncementsArchive";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyOwnerArchive</c>.</summary>
        public const string OnlyOwnerArchive = Prefix + "Errors.OnlyOwnerArchive";

        /// <summary>Catalog key <c>EasyChatz/Errors.OnlyOwnerRestore</c>.</summary>
        public const string OnlyOwnerRestore = Prefix + "Errors.OnlyOwnerRestore";

        /// <summary>Catalog key <c>EasyChatz/Errors.BlocksOff</c>.</summary>
        public const string BlocksOff = Prefix + "Errors.BlocksOff";

        /// <summary>Catalog key <c>EasyChatz/Errors.ChooseBlock</c>.</summary>
        public const string ChooseBlock = Prefix + "Errors.ChooseBlock";

        /// <summary>Catalog key <c>EasyChatz/Errors.CantBlockSelf</c>.</summary>
        public const string CantBlockSelf = Prefix + "Errors.CantBlockSelf";

        /// <summary>Catalog key <c>EasyChatz/Errors.RoomsOff</c>.</summary>
        public const string RoomsOff = Prefix + "Errors.RoomsOff";

        /// <summary>Catalog key <c>EasyChatz/Errors.NeedRoomName</c>.</summary>
        public const string NeedRoomName = Prefix + "Errors.NeedRoomName";

        /// <summary>Catalog key <c>EasyChatz/Errors.RoomNameTooLong</c>.</summary>
        public const string RoomNameTooLong = Prefix + "Errors.RoomNameTooLong";

        /// <summary>Catalog key <c>EasyChatz/Errors.NameReserved</c>.</summary>
        public const string NameReserved = Prefix + "Errors.NameReserved";

        /// <summary>Catalog key <c>EasyChatz/Errors.RoomNameTaken</c>.</summary>
        public const string RoomNameTaken = Prefix + "Errors.RoomNameTaken";

        /// <summary>Catalog key <c>EasyChatz/Errors.NeedMessage</c>.</summary>
        public const string NeedMessage = Prefix + "Errors.NeedMessage";

        /// <summary>Catalog key <c>EasyChatz/Errors.MessageTooLong</c>.</summary>
        public const string MessageTooLong = Prefix + "Errors.MessageTooLong";

        /// <summary>Catalog key <c>EasyChatz/Errors.ConnectionsOff</c>.</summary>
        public const string ConnectionsOff = Prefix + "Errors.ConnectionsOff";

        /// <summary>Catalog key <c>EasyChatz/Errors.NoRequest</c>.</summary>
        public const string NoRequest = Prefix + "Errors.NoRequest";

        /// <summary>Catalog key <c>EasyChatz/Errors.NeedSender</c>.</summary>
        public const string NeedSender = Prefix + "Errors.NeedSender";

        /// <summary>Catalog key <c>EasyChatz/Errors.Gone</c>.</summary>
        public const string Gone = Prefix + "Errors.Gone";

        /// <summary>Catalog key <c>EasyChatz/Errors.NoPermission</c>.</summary>
        public const string NoPermission = Prefix + "Errors.NoPermission";

        /// <summary>Catalog key <c>EasyChatz/Errors.ConflictGeneric</c>.</summary>
        public const string ConflictGeneric = Prefix + "Errors.ConflictGeneric";

        /// <summary>Catalog key <c>EasyChatz/Errors.InvalidValues</c>.</summary>
        public const string InvalidValues = Prefix + "Errors.InvalidValues";

        /// <summary>Catalog key <c>EasyChatz/Errors.Unavailable</c>.</summary>
        public const string Unavailable = Prefix + "Errors.Unavailable";

        /// <summary>Catalog key <c>EasyChatz/Errors.TryAgain</c>.</summary>
        public const string TryAgain = Prefix + "Errors.TryAgain";
    }
}
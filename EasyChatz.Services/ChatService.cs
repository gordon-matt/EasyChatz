using System.Linq.Expressions;
using System.Text.RegularExpressions;

namespace EasyChatz.Services;

/// <inheritdoc cref="IChatService"/>
public sealed partial class ChatService(
    ILogger<ChatService> logger,
    IOptions<EasyChatzOptions> options,
    IRepository<ChatRoom> rooms,
    IRepository<ChatMessage> messages,
    IRepository<ChatUserBlock> blocks,
    IRepository<ChatConnection> connections,
    IChatNotificationService notifications,
    IChatUserDirectory directory,
    IChatCurrentUser currentUser,
    IChatRealtime realtime,
    IChatTenant tenants) : IChatService
{
    /// <inheritdoc />
    public async Task<Result<ChatUser>> GetCurrentUserAsync(CancellationToken cancellationToken = default)
    {
        var actor = await currentUser.GetAsync(cancellationToken);
        return actor is null
            ? Result<ChatUser>.Unauthorized(EasyChatzText.Get(EasyChatzStrings.Errors.SignIn))
            : Result<ChatUser>.Success(actor);
    }

    /// <inheritdoc />
    public Task<Result<ChatFeaturesDto>> GetFeaturesAsync(CancellationToken cancellationToken = default)
    {
        var value = options.Value;
        return Task.FromResult(Result<ChatFeaturesDto>.Success(
            new ChatFeaturesDto(value.AllowRoomArchive, value.AllowUserBlocks, value.AllowMessageDelete, value.AllowRooms, value.RequireConnections)));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ChatRoomDto>>> GetRoomsAsync(CancellationToken cancellationToken = default)
    {
        if (!options.Value.AllowRooms)
        {
            return Result<IReadOnlyList<ChatRoomDto>>.Success([]);
        }

        await EnsureAnnouncementsAsync(cancellationToken);

        string tenant = Tenant;
        string announcements = options.Value.AnnouncementsRoomName;
        var found = (await rooms.FindAsync(new SearchOptions<ChatRoom>
        {
            Query = room => room.TenantId == tenant,
            OrderBy = query => query.OrderByDescending(r => r.Name == announcements).ThenBy(r => r.Name),
            CancellationToken = cancellationToken,
        })).ToList();

        var names = await NamesAsync(found.Select(r => r.AdminUserId), cancellationToken);
        return Result<IReadOnlyList<ChatRoomDto>>.Success(found.Select(r => ToRoom(r, names)).ToList());
    }

    /// <inheritdoc />
    public async Task<Result<ChatRoomDto>> GetRoomAsync(int roomId, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<ChatRoomDto>() is { } closed)
        {
            return closed;
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<ChatRoomDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        var names = await NamesAsync([room.AdminUserId], cancellationToken);
        return Result<ChatRoomDto>.Success(ToRoom(room, names));
    }

    /// <inheritdoc />
    public async Task<Result<ChatRoomDto>> CreateRoomAsync(string name, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<ChatRoomDto>() is { } closed)
        {
            return closed;
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatRoomDto>();
        }

        if (!actor.Value.CanCreateRooms)
        {
            return Result<ChatRoomDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.CantCreateRooms));
        }

        var validated = await ValidateRoomNameAsync(name, existingId: null, cancellationToken);
        if (!validated.IsSuccess)
        {
            return validated.To<ChatRoomDto>();
        }

        var saved = await rooms.InsertAsync(new ChatRoom
        {
            TenantId = Tenant,
            Name = validated.Value,
            AdminUserId = actor.Value.Id,
            CreatedAtUtc = DateTime.UtcNow,
        }, ContextOptions.ForCancellationToken(cancellationToken));

        logger.LogInformation("User {UserId} created room {RoomId} '{Name}'", actor.Value.Id, saved.Id, saved.Name);

        var dto = new ChatRoomDto(saved.Id, saved.Name, saved.AdminUserId, actor.Value.DisplayName);
        await realtime.PublishRoomAddedAsync(dto, cancellationToken);
        return Result<ChatRoomDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result<ChatRoomUpdatedDto>> UpdateRoomAsync(int roomId, string name, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<ChatRoomUpdatedDto>() is { } closed)
        {
            return closed;
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatRoomUpdatedDto>();
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<ChatRoomUpdatedDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        if (IsAnnouncements(room.Name))
        {
            return Result<ChatRoomUpdatedDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.AnnouncementsRename));
        }

        if (!string.Equals(room.AdminUserId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatRoomUpdatedDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.OnlyOwnerRename));
        }

        string previous = room.Name;
        var validated = await ValidateRoomNameAsync(name, room.Id, cancellationToken);
        if (!validated.IsSuccess)
        {
            return validated.To<ChatRoomUpdatedDto>();
        }

        room.Name = validated.Value;
        await rooms.UpdateAsync(room, ContextOptions.ForCancellationToken(cancellationToken));

        var dto = new ChatRoomUpdatedDto(room.Id, room.Name, previous, room.AdminUserId, actor.Value.DisplayName);
        await realtime.PublishRoomUpdatedAsync(dto, cancellationToken);
        return Result<ChatRoomUpdatedDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result<ChatRoomRemovedDto>> DeleteRoomAsync(int roomId, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<ChatRoomRemovedDto>() is { } closed)
        {
            return closed;
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatRoomRemovedDto>();
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<ChatRoomRemovedDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        if (IsAnnouncements(room.Name))
        {
            return Result<ChatRoomRemovedDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.AnnouncementsDelete));
        }

        if (!actor.Value.IsAdministrator && !string.Equals(room.AdminUserId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatRoomRemovedDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.OnlyOwnerDelete));
        }

        var dto = new ChatRoomRemovedDto(room.Id, room.Name);
        await rooms.DeleteAsync(room, ContextOptions.ForCancellationToken(cancellationToken));
        logger.LogInformation("User {UserId} deleted room {RoomId}", actor.Value.Id, roomId);

        await realtime.PublishRoomRemovedAsync(dto, cancellationToken);
        return Result<ChatRoomRemovedDto>.Success(dto);
    }

    /// <inheritdoc />
    public Task<Result<ChatRoomDto>> ArchiveRoomAsync(int roomId, CancellationToken cancellationToken = default) =>
        SetArchivedAsync(roomId, archived: true, cancellationToken);

    /// <inheritdoc />
    public Task<Result<ChatRoomDto>> UnarchiveRoomAsync(int roomId, CancellationToken cancellationToken = default) =>
        SetArchivedAsync(roomId, archived: false, cancellationToken);

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ChatMessageDto>>> GetRoomMessagesAsync(
        int roomId, int? take = null, int? beforeId = null, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<IReadOnlyList<ChatMessageDto>>() is { } closed)
        {
            return closed;
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<IReadOnlyList<ChatMessageDto>>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        var page = await PageAsync(
            m => m.ToRoomId == roomId && (beforeId == null || m.Id < beforeId),
            take,
            cancellationToken);

        return Result<IReadOnlyList<ChatMessageDto>>.Success(await MapAsync(page, room.Name, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<ChatMessageDto>> SendRoomMessageAsync(int roomId, string content, CancellationToken cancellationToken = default)
    {
        if (RoomsClosed<ChatMessageDto>() is { } closed)
        {
            return closed;
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatMessageDto>();
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<ChatMessageDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        if (IsAnnouncements(room.Name) && !actor.Value.IsAdministrator)
        {
            return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.OnlyAdminPost));
        }

        if (options.Value.AllowRoomArchive && room.IsArchived)
        {
            return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.RoomArchived));
        }

        var clean = await CleanMessageAsync(content, allowMentions: true, cancellationToken);
        if (!clean.IsSuccess)
        {
            return clean.To<ChatMessageDto>();
        }

        var saved = await messages.InsertAsync(new ChatMessage
        {
            TenantId = Tenant,
            Content = clean.Value,
            Timestamp = DateTime.UtcNow,
            FromUserId = actor.Value.Id,
            ToRoomId = room.Id,
        }, ContextOptions.ForCancellationToken(cancellationToken));

        var mentioned = ChatMentions.UserIds(saved.Content)
            .Where(id => !string.Equals(id, actor.Value.Id, StringComparison.Ordinal))
            .ToList();
        foreach (string userId in mentioned)
        {
            await notifications.CreateAsync(saved.Id, actor.Value.Id, userId, cancellationToken);
            await realtime.PublishUnreadChangedAsync(userId, cancellationToken);
        }

        var dto = ToMessage(saved, actor.Value.DisplayName, room.Name);
        await realtime.PublishRoomMessageAsync(dto, cancellationToken);
        if (mentioned.Count > 0)
        {
            // The room broadcast only reaches people who have that room open.
            await realtime.PublishMentionAsync(dto, mentioned, cancellationToken);
        }

        return Result<ChatMessageDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ChatConversationDto>>> GetConversationsAsync(CancellationToken cancellationToken = default)
    {
        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<IReadOnlyList<ChatConversationDto>>();
        }

        if (options.Value.RequireConnections)
        {
            return await ConnectedConversationsAsync(actor.Value.Id, cancellationToken);
        }

        var latest = await PartnerActivityAsync(actor.Value.Id, cancellationToken);
        if (options.Value.AllowUserBlocks)
        {
            // A block with no messages yet still has to be known, so the client can hide that person.
            string tenant = Tenant;
            var blockers = await blocks.FindAsync(new SearchOptions<ChatUserBlock>
            {
                Query = b => b.TenantId == tenant && b.BlockedUserId == actor.Value.Id,
                CancellationToken = cancellationToken,
            });
            var known = new HashSet<string>(latest.Select(p => p.UserId), StringComparer.Ordinal);
            foreach (var blocker in blockers)
            {
                if (known.Add(blocker.BlockerUserId))
                {
                    latest.Add(new PartnerActivity(blocker.BlockerUserId, blocker.CreatedAtUtc));
                }
            }
        }

        var unread = await UnreadCountsAsync(cancellationToken);
        var people = await directory.FindManyAsync(latest.Select(p => p.UserId), cancellationToken);
        var blockState = await BlocksBetweenAsync(actor.Value.Id, latest.Select(p => p.UserId), cancellationToken);

        return Result<IReadOnlyList<ChatConversationDto>>.Success(latest.Select(p => new ChatConversationDto(
            p.UserId,
            people.TryGetValue(p.UserId, out var person) ? person.DisplayName : p.UserId,
            unread.GetValueOrDefault(p.UserId),
            blockState.ByMe.Contains(p.UserId),
            blockState.ByThem.Contains(p.UserId))).ToList());
    }

    /// <inheritdoc />
    public async Task<Result<ChatConversationDto>> GetConversationAsync(string userId, CancellationToken cancellationToken = default)
    {
        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatConversationDto>();
        }

        var person = await directory.FindAsync(userId, cancellationToken);
        return person is null
            ? Result<ChatConversationDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.PersonMissing))
            : Result<ChatConversationDto>.Success(await ConversationAsync(actor.Value.Id, person, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ChatMessageDto>>> GetPrivateMessagesAsync(
        string otherUserId, int? take = null, int? beforeId = null, CancellationToken cancellationToken = default)
    {
        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<IReadOnlyList<ChatMessageDto>>();
        }

        string me = actor.Value.Id;
        var page = await PageAsync(
            m => m.ToUserId != null &&
                 ((m.FromUserId == me && m.ToUserId == otherUserId) || (m.FromUserId == otherUserId && m.ToUserId == me)) &&
                 (beforeId == null || m.Id < beforeId),
            take,
            cancellationToken);

        return Result<IReadOnlyList<ChatMessageDto>>.Success(await MapAsync(page, roomName: null, cancellationToken));
    }

    /// <inheritdoc />
    public async Task<Result<ChatMessageDto>> SendPrivateMessageAsync(string toUserId, string content, CancellationToken cancellationToken = default)
    {
        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatMessageDto>();
        }

        if (string.IsNullOrWhiteSpace(toUserId))
        {
            return Result<ChatMessageDto>.Invalid(new ValidationError(nameof(toUserId), EasyChatzText.Get(EasyChatzStrings.Errors.ChooseSomeone)));
        }

        if (string.Equals(toUserId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatMessageDto>.Invalid(new ValidationError(nameof(toUserId), EasyChatzText.Get(EasyChatzStrings.Errors.CantMessageSelf)));
        }

        var recipient = await directory.FindAsync(toUserId, cancellationToken);
        if (recipient is null)
        {
            return Result<ChatMessageDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.PersonMissing));
        }

        if (options.Value.AllowUserBlocks && await IsBlockedAsync(recipient.Id, actor.Value.Id, cancellationToken))
        {
            return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.CantMessagePerson));
        }

        if (options.Value.RequireConnections)
        {
            var link = await FindConnectionAsync(actor.Value.Id, recipient.Id, cancellationToken);
            if (link is not { Status: ChatConnectionState.Accepted })
            {
                return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.NotConnectedYet));
            }
        }

        var clean = await CleanMessageAsync(content, allowMentions: false, cancellationToken);
        if (!clean.IsSuccess)
        {
            return clean.To<ChatMessageDto>();
        }

        var saved = await messages.InsertAsync(new ChatMessage
        {
            TenantId = Tenant,
            Content = clean.Value,
            Timestamp = DateTime.UtcNow,
            FromUserId = actor.Value.Id,
            ToUserId = recipient.Id,
        }, ContextOptions.ForCancellationToken(cancellationToken));

        await notifications.CreateAsync(saved.Id, actor.Value.Id, recipient.Id, cancellationToken);
        await RememberConnectionAsync(actor.Value.Id, recipient.Id, cancellationToken);

        var dto = ToMessage(saved, actor.Value.DisplayName, roomName: null);
        await realtime.PublishPrivateMessageAsync(dto, cancellationToken);
        return Result<ChatMessageDto>.Success(dto);
    }

    /// <inheritdoc />
    public Task<Result<ChatConversationDto>> BlockUserAsync(string userId, CancellationToken cancellationToken = default) =>
        SetBlockedAsync(userId, blocked: true, cancellationToken);

    /// <inheritdoc />
    public Task<Result<ChatConversationDto>> UnblockUserAsync(string userId, CancellationToken cancellationToken = default) =>
        SetBlockedAsync(userId, blocked: false, cancellationToken);

    /// <inheritdoc />
    public async Task<Result<ChatMessageDto>> DeleteMessageAsync(int messageId, CancellationToken cancellationToken = default)
    {
        if (!options.Value.AllowMessageDelete)
        {
            return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.DeletesOff));
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatMessageDto>();
        }

        var message = await FindMessageAsync(messageId, cancellationToken);
        if (message is null)
        {
            return Result<ChatMessageDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.MessageMissing));
        }

        if (!string.Equals(message.FromUserId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatMessageDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.OnlyOwnMessages));
        }

        if (!message.IsDeleted)
        {
            message.IsDeleted = true;
            message.DeletedAtUtc = DateTime.UtcNow;
            message.DeletedByUserId = actor.Value.Id;
            message.Content = string.Empty;
            await messages.UpdateAsync(message, ContextOptions.ForCancellationToken(cancellationToken));
            logger.LogInformation("User {UserId} deleted message {MessageId}", actor.Value.Id, messageId);
        }

        string? roomName = null;
        if (message.ToRoomId is int roomId)
        {
            roomName = (await FindRoomAsync(roomId, cancellationToken))?.Name;
        }

        var names = await NamesAsync(
            new[] { message.FromUserId, message.DeletedByUserId ?? string.Empty }.Where(id => id.Length > 0),
            cancellationToken);
        var dto = ToMessage(
            message,
            NameOf(names, message.FromUserId),
            roomName,
            message.DeletedByUserId is null ? null : NameOf(names, message.DeletedByUserId));
        await realtime.PublishMessageDeletedAsync(dto, cancellationToken);
        return Result<ChatMessageDto>.Success(dto);
    }

    /// <inheritdoc />
    public async Task<Result<IReadOnlyList<ChatMentionDto>>> SearchMentionsAsync(string? term, int take = 8, CancellationToken cancellationToken = default)
    {
        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<IReadOnlyList<ChatMentionDto>>();
        }

        string query = term?.Trim() ?? string.Empty;
        int count = Math.Clamp(take, 1, 20);

        // One extra, so dropping the signed-in user still leaves a full list.
        var found = await directory.SearchAsync(query, count + 1, cancellationToken);
        var people = found
            .Where(p => !string.Equals(p.Id, actor.Value.Id, StringComparison.Ordinal))
            .Take(count)
            .Select(p => new ChatMentionDto(p.Id, p.DisplayName))
            .ToList();

        return Result<IReadOnlyList<ChatMentionDto>>.Success(people);
    }

    private async Task<Result<ChatRoomDto>> SetArchivedAsync(int roomId, bool archived, CancellationToken cancellationToken)
    {
        if (RoomsClosed<ChatRoomDto>() is { } closed)
        {
            return closed;
        }

        if (!options.Value.AllowRoomArchive)
        {
            return Result<ChatRoomDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.ArchiveOff));
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatRoomDto>();
        }

        var room = await FindRoomAsync(roomId, cancellationToken);
        if (room is null)
        {
            return Result<ChatRoomDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.RoomMissing));
        }

        if (IsAnnouncements(room.Name))
        {
            return Result<ChatRoomDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.AnnouncementsArchive));
        }

        if (!actor.Value.IsAdministrator && !string.Equals(room.AdminUserId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatRoomDto>.Forbidden(archived
                ? EasyChatzText.Get(EasyChatzStrings.Errors.OnlyOwnerArchive)
                : EasyChatzText.Get(EasyChatzStrings.Errors.OnlyOwnerRestore));
        }

        if (room.IsArchived != archived)
        {
            room.IsArchived = archived;
            room.ArchivedAtUtc = archived ? DateTime.UtcNow : null;
            room.ArchivedByUserId = archived ? actor.Value.Id : null;
            await rooms.UpdateAsync(room, ContextOptions.ForCancellationToken(cancellationToken));
            logger.LogInformation(
                "User {UserId} {Action} room {RoomId}",
                actor.Value.Id,
                archived ? "archived" : "restored",
                roomId);
        }

        var names = await NamesAsync([room.AdminUserId], cancellationToken);
        var dto = ToRoom(room, names);
        await realtime.PublishRoomArchivedAsync(dto, cancellationToken);
        return Result<ChatRoomDto>.Success(dto);
    }

    private async Task<Result<ChatConversationDto>> SetBlockedAsync(string userId, bool blocked, CancellationToken cancellationToken)
    {
        if (!options.Value.AllowUserBlocks)
        {
            return Result<ChatConversationDto>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.BlocksOff));
        }

        var actor = await RequireAsync(cancellationToken);
        if (!actor.IsSuccess)
        {
            return actor.To<ChatConversationDto>();
        }

        if (string.IsNullOrWhiteSpace(userId))
        {
            return Result<ChatConversationDto>.Invalid(new ValidationError(nameof(userId), EasyChatzText.Get(EasyChatzStrings.Errors.ChooseBlock)));
        }

        if (string.Equals(userId, actor.Value.Id, StringComparison.Ordinal))
        {
            return Result<ChatConversationDto>.Invalid(new ValidationError(nameof(userId), EasyChatzText.Get(EasyChatzStrings.Errors.CantBlockSelf)));
        }

        var person = await directory.FindAsync(userId, cancellationToken);
        if (person is null)
        {
            return Result<ChatConversationDto>.NotFound(EasyChatzText.Get(EasyChatzStrings.Errors.PersonMissing));
        }

        string tenant = Tenant;
        var existing = (await blocks.FindAsync(new SearchOptions<ChatUserBlock>
        {
            Query = b => b.TenantId == tenant && b.BlockerUserId == actor.Value.Id && b.BlockedUserId == person.Id,
            CancellationToken = cancellationToken,
        })).FirstOrDefault();

        if (blocked && existing is null)
        {
            await blocks.InsertAsync(new ChatUserBlock
            {
                TenantId = tenant,
                BlockerUserId = actor.Value.Id,
                BlockedUserId = person.Id,
                CreatedAtUtc = DateTime.UtcNow,
            }, ContextOptions.ForCancellationToken(cancellationToken));
            logger.LogInformation("User {UserId} blocked {BlockedUserId}", actor.Value.Id, person.Id);
        }
        else if (!blocked && existing is not null)
        {
            await blocks.DeleteAsync(existing, ContextOptions.ForCancellationToken(cancellationToken));
            logger.LogInformation("User {UserId} unblocked {BlockedUserId}", actor.Value.Id, person.Id);
        }

        await realtime.PublishUserBlockChangedAsync(
            new ChatBlockChangedDto(actor.Value.Id, person.Id, blocked),
            cancellationToken);

        return Result<ChatConversationDto>.Success(await ConversationAsync(actor.Value.Id, person, cancellationToken));
    }

    private string Tenant => Constants.TenantKey(tenants.TenantId);

    private async Task<ChatRoom?> FindRoomAsync(int roomId, CancellationToken cancellationToken)
    {
        string tenant = Tenant;
        return await rooms.FindOneAsync(new SearchOptions<ChatRoom>
        {
            Query = room => room.Id == roomId && room.TenantId == tenant,
            CancellationToken = cancellationToken,
        });
    }

    private async Task<ChatMessage?> FindMessageAsync(int messageId, CancellationToken cancellationToken)
    {
        string tenant = Tenant;
        return await messages.FindOneAsync(new SearchOptions<ChatMessage>
        {
            Query = message => message.Id == messageId && message.TenantId == tenant,
            CancellationToken = cancellationToken,
        });
    }

    /// <summary>Each tenant gets its own Announcements room the first time someone lists rooms.</summary>
    private async Task EnsureAnnouncementsAsync(CancellationToken cancellationToken)
    {
        string tenant = Tenant;
        string name = options.Value.AnnouncementsRoomName;
        if (await rooms.ExistsAsync(
            room => room.TenantId == tenant && room.Name == name,
            ContextOptions.ForCancellationToken(cancellationToken)))
        {
            return;
        }

        try
        {
            await rooms.InsertAsync(new ChatRoom
            {
                TenantId = tenant,
                Name = name,
                AdminUserId = Constants.SystemUserId,
                CreatedAtUtc = DateTime.UtcNow,
            }, ContextOptions.ForCancellationToken(cancellationToken));
            logger.LogInformation("Created the {Room} room for tenant {TenantId}", name, tenant);
        }
        catch (DbUpdateException)
        {
            // Another request created this tenant's room first.
        }
    }

    private async Task<bool> IsBlockedAsync(string blockerUserId, string blockedUserId, CancellationToken cancellationToken)
    {
        string tenant = Tenant;
        return await blocks.ExistsAsync(
            b => b.TenantId == tenant && b.BlockerUserId == blockerUserId && b.BlockedUserId == blockedUserId,
            ContextOptions.ForCancellationToken(cancellationToken));
    }

    private async Task<ChatConversationDto> ConversationAsync(string userId, ChatUser person, CancellationToken cancellationToken)
    {
        var unread = await UnreadCountsAsync(cancellationToken);
        var blockState = await BlocksBetweenAsync(userId, [person.Id], cancellationToken);
        var link = options.Value.RequireConnections
            ? await FindConnectionAsync(userId, person.Id, cancellationToken)
            : null;
        return new ChatConversationDto(
            person.Id,
            person.DisplayName,
            unread.GetValueOrDefault(person.Id),
            blockState.ByMe.Contains(person.Id),
            blockState.ByThem.Contains(person.Id),
            options.Value.RequireConnections ? StatusFor(userId, link) : ChatConnectionStatus.Accepted,
            link is { Status: ChatConnectionState.Pending } && link.Introduction.Length > 0 ? link.Introduction : null);
    }

    private async Task<BlockSets> BlocksBetweenAsync(string userId, IEnumerable<string> otherUserIds, CancellationToken cancellationToken)
    {
        if (!options.Value.AllowUserBlocks)
        {
            return BlockSets.None;
        }

        var others = otherUserIds
            .Where(id => !string.IsNullOrEmpty(id))
            .Distinct(StringComparer.Ordinal)
            .ToList();
        if (others.Count == 0)
        {
            return BlockSets.None;
        }

        string tenant = Tenant;
        var rows = await blocks.FindAsync(new SearchOptions<ChatUserBlock>
        {
            Query = b => b.TenantId == tenant
                && ((b.BlockerUserId == userId && others.Contains(b.BlockedUserId))
                    || (b.BlockedUserId == userId && others.Contains(b.BlockerUserId))),
            CancellationToken = cancellationToken,
        });

        var byMe = new HashSet<string>(StringComparer.Ordinal);
        var byThem = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            if (string.Equals(row.BlockerUserId, userId, StringComparison.Ordinal))
            {
                byMe.Add(row.BlockedUserId);
            }
            else
            {
                byThem.Add(row.BlockerUserId);
            }
        }

        return new BlockSets(byMe, byThem);
    }

    private Result<T>? RoomsClosed<T>() =>
        options.Value.AllowRooms ? null : Result<T>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.RoomsOff));

    private async Task<Result<ChatUser>> RequireAsync(CancellationToken cancellationToken)
    {
        var actor = await currentUser.GetAsync(cancellationToken);
        return actor is null
            ? Result<ChatUser>.Unauthorized(EasyChatzText.Get(EasyChatzStrings.Errors.SignIn))
            : Result<ChatUser>.Success(actor);
    }

    private async Task<Result<string>> ValidateRoomNameAsync(string? name, int? existingId, CancellationToken cancellationToken)
    {
        string trimmed = name?.Trim() ?? string.Empty;
        if (trimmed.Length == 0)
        {
            return Result<string>.Invalid(new ValidationError(nameof(name), EasyChatzText.Get(EasyChatzStrings.Errors.NeedRoomName)));
        }

        int max = Math.Clamp(options.Value.MaxRoomNameLength, 1, Constants.MaxLengths.RoomName);
        if (trimmed.Length > max)
        {
            return Result<string>.Invalid(new ValidationError(nameof(name), EasyChatzText.Get(EasyChatzStrings.Errors.RoomNameTooLong, max)));
        }

        if (IsAnnouncements(trimmed))
        {
            return Result<string>.Forbidden(EasyChatzText.Get(EasyChatzStrings.Errors.NameReserved, options.Value.AnnouncementsRoomName));
        }

        string tenant = Tenant;
        string lowered = trimmed.ToLower();
        bool taken = await rooms.ExistsAsync(
            r => r.TenantId == tenant && r.Name.ToLower() == lowered && (existingId == null || r.Id != existingId),
            ContextOptions.ForCancellationToken(cancellationToken));

        return taken
            ? Result<string>.Conflict(EasyChatzText.Get(EasyChatzStrings.Errors.RoomNameTaken, trimmed))
            : Result<string>.Success(trimmed);
    }

    /// <summary>
    /// Strips markup, then settles mentions: in a room each token is checked against the directory
    /// and rewritten with the person's real name, so a hand-built token cannot pose as someone else.
    /// Anywhere else tokens are flattened to plain text.
    /// </summary>
    private async Task<Result<string>> CleanMessageAsync(string? content, bool allowMentions, CancellationToken cancellationToken)
    {
        string clean = string.IsNullOrWhiteSpace(content) ? string.Empty : StripHtmlRegex().Replace(content, string.Empty).Trim();
        if (clean.Length == 0)
        {
            return Result<string>.Invalid(new ValidationError(nameof(content), EasyChatzText.Get(EasyChatzStrings.Errors.NeedMessage)));
        }

        var mentioned = allowMentions ? ChatMentions.UserIds(clean) : [];
        if (mentioned.Count > 0)
        {
            var known = await directory.FindManyAsync(mentioned, cancellationToken);
            clean = ChatMentions.Normalize(clean, known);
        }
        else
        {
            clean = ChatMentions.ToPlainText(clean);
        }

        int max = Math.Clamp(options.Value.MaxMessageLength, 1, Constants.MaxLengths.Message);
        return clean.Length > max
            ? Result<string>.Invalid(new ValidationError(nameof(content), EasyChatzText.Get(EasyChatzStrings.Errors.MessageTooLong, max)))
            : Result<string>.Success(clean);
    }

    private bool IsAnnouncements(string name) =>
        string.Equals(name, options.Value.AnnouncementsRoomName, StringComparison.OrdinalIgnoreCase);

    private int PageSize(int? take) =>
        Math.Clamp(take ?? options.Value.DefaultPageSize, 1, Math.Max(1, options.Value.MaxPageSize));

    private async Task<List<ChatMessage>> PageAsync(
        Expression<Func<ChatMessage, bool>> query,
        int? take,
        CancellationToken cancellationToken)
    {
        var parameter = query.Parameters[0];
        var scoped = Expression.Lambda<Func<ChatMessage, bool>>(
            Expression.AndAlso(
                Expression.Equal(
                    Expression.Property(parameter, nameof(ChatMessage.TenantId)),
                    Expression.Constant(Tenant)),
                query.Body),
            parameter);

        var found = await messages.FindAsync(new SearchOptions<ChatMessage>
        {
            Query = scoped,
            OrderBy = q => q.OrderByDescending(m => m.Id),
            PageNumber = 1,
            PageSize = PageSize(take),
            CancellationToken = cancellationToken,
        });

        return found.OrderBy(m => m.Id).ToList();
    }

    private async Task<IReadOnlyList<ChatMessageDto>> MapAsync(IReadOnlyList<ChatMessage> page, string? roomName, CancellationToken cancellationToken)
    {
        var names = await NamesAsync(
            page.SelectMany(m => new[] { m.FromUserId, m.DeletedByUserId ?? string.Empty }).Where(id => id.Length > 0),
            cancellationToken);
        return page.Select(m => ToMessage(
            m,
            NameOf(names, m.FromUserId),
            roomName,
            m.DeletedByUserId is null ? null : NameOf(names, m.DeletedByUserId))).ToList();
    }

    private async Task<IReadOnlyDictionary<string, string>> NamesAsync(IEnumerable<string> userIds, CancellationToken cancellationToken)
    {
        var people = await directory.FindManyAsync(userIds, cancellationToken);
        return people.ToDictionary(p => p.Key, p => p.Value.DisplayName, StringComparer.Ordinal);
    }

    private string NameOf(IReadOnlyDictionary<string, string> names, string userId)
    {
        if (string.Equals(userId, Constants.SystemUserId, StringComparison.Ordinal))
        {
            string displayName = options.Value.SystemDisplayName;
            return string.IsNullOrWhiteSpace(displayName) ? "EasyChatz" : displayName.Trim();
        }

        return names.TryGetValue(userId, out string? name) && !string.IsNullOrWhiteSpace(name) ? name : userId;
    }

    private ChatRoomDto ToRoom(ChatRoom room, IReadOnlyDictionary<string, string> names) =>
        new(room.Id, room.Name, room.AdminUserId, NameOf(names, room.AdminUserId), room.IsArchived);

    private static ChatMessageDto ToMessage(ChatMessage message, string fromDisplayName, string? roomName, string? deletedByDisplayName = null) =>
        new(
            message.Id,
            message.IsDeleted ? string.Empty : message.Content,
            message.Timestamp,
            message.FromUserId,
            fromDisplayName,
            message.ToRoomId,
            roomName,
            message.ToUserId,
            message.IsDeleted,
            message.IsDeleted ? message.DeletedByUserId : null,
            message.IsDeleted ? deletedByDisplayName : null,
            message.IsDeleted ? message.DeletedAtUtc : null);

    private async Task<List<PartnerActivity>> PartnerActivityAsync(string userId, CancellationToken cancellationToken)
    {
        string tenant = Tenant;
        List<PartnerRow> rows;
        using (var connection = messages.OpenConnection())
        {
            rows = await connection.Query(m => m.TenantId == tenant && m.ToUserId != null && (m.FromUserId == userId || m.ToUserId == userId))
                .Select(m => new PartnerRow(m.FromUserId, m.ToUserId!, m.Timestamp))
                .ToListAsync(cancellationToken);
        }

        return rows
            .Select(r => new PartnerActivity(r.FromUserId == userId ? r.ToUserId : r.FromUserId, r.Timestamp))
            .GroupBy(r => r.UserId, StringComparer.Ordinal)
            .Select(g => new PartnerActivity(g.Key, g.Max(x => x.Timestamp)))
            .OrderByDescending(r => r.Timestamp)
            .ToList();
    }

    private async Task<Dictionary<string, int>> UnreadCountsAsync(CancellationToken cancellationToken)
    {
        var unread = await notifications.GetUnreadAsync(cancellationToken);
        return !unread.IsSuccess || unread.Value is null
            ? new Dictionary<string, int>(StringComparer.Ordinal)
            : unread.Value.ToDictionary(c => c.UserId, c => c.UnreadCount, StringComparer.Ordinal);
    }

    [GeneratedRegex(@"<.*?>")]
    private static partial Regex StripHtmlRegex();

    private sealed record PartnerRow(string FromUserId, string ToUserId, DateTime Timestamp);

    private sealed record PartnerActivity(string UserId, DateTime Timestamp);

    private sealed record BlockSets(HashSet<string> ByMe, HashSet<string> ByThem)
    {
        public static BlockSets None { get; } = new(new HashSet<string>(StringComparer.Ordinal), new HashSet<string>(StringComparer.Ordinal));
    }
}
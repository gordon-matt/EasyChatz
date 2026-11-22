using System.Diagnostics;

namespace EasyChatz.Data.Entities;

/// <summary>A room message or a direct message. A room id and a recipient id are never both set.</summary>
[DebuggerDisplay("{FromUserId}: {Content}")]
public class ChatMessage : BaseEntity<int>
{
    /// <summary>Host tenant key. Empty for a single-tenant host.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>The stored text. Markup is stripped before it is saved, and it is cleared when the author deletes the message.</summary>
    public string Content { get; set; } = string.Empty;

    /// <summary>When the message was sent, in UTC.</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>The author.</summary>
    public string FromUserId { get; set; } = string.Empty;

    /// <summary>Set for room messages. Null for a direct message.</summary>
    public int? ToRoomId { get; set; }

    /// <summary>Set for a direct message. Null for a room message.</summary>
    public string? ToUserId { get; set; }

    /// <summary>The text is cleared. The row stays so the thread can say who deleted it and when.</summary>
    public bool IsDeleted { get; set; }

    /// <summary>When the author deleted it, in UTC. Null until then.</summary>
    public DateTime? DeletedAtUtc { get; set; }

    /// <summary>The author, once they delete it.</summary>
    public string? DeletedByUserId { get; set; }

    /// <summary>The room, when this is a room message.</summary>
    public virtual ChatRoom? ToRoom { get; set; }

    /// <summary>Unread notices created for this message. Deleting the message deletes them.</summary>
    public virtual ICollection<MessageNotification> Notifications { get; set; } = [];
}

/// <summary>Maps a message. Deleting the room deletes its messages.</summary>
public class ChatMessageMap : IEntityTypeConfiguration<ChatMessage>
{
    /// <summary>Maps the message table, the cascade from its room, and the indexes used to page a thread.</summary>
    /// <param name="builder">The builder for <see cref="ChatMessage"/>.</param>
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable(Constants.Tables.Messages, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.TenantId).IsRequired().HasMaxLength(Constants.MaxLengths.TenantId).IsUnicode(false).HasDefaultValue(string.Empty);
        builder.Property(m => m.Content).IsRequired().HasMaxLength(Constants.MaxLengths.Message).IsUnicode(true);
        builder.Property(m => m.FromUserId).IsRequired().HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.Property(m => m.ToUserId).HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.Property(m => m.Timestamp).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.DeletedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.DeletedByUserId).HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);

        builder.HasOne(m => m.ToRoom)
            .WithMany(m => m.Messages)
            .HasForeignKey(m => m.ToRoomId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.TenantId, m.ToRoomId, m.Id });
        builder.HasIndex(m => new { m.TenantId, m.FromUserId, m.ToUserId, m.Id });
        builder.HasIndex(m => new { m.TenantId, m.ToUserId, m.FromUserId, m.Id });
    }
}

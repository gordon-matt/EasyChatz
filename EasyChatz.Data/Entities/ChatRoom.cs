using System.Diagnostics;

namespace EasyChatz.Data.Entities;

/// <summary>
/// A named room. The person who created it is the owner.
/// Announcements is seeded, and it cannot be renamed, archived, or deleted.
/// </summary>
[DebuggerDisplay("{Name}")]
public class ChatRoom : BaseEntity<int>
{
    /// <summary>Host tenant key. Empty for a single-tenant host.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>The room name. Unique within a tenant, ignoring case.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>The owner. They can rename the room. They or an administrator can delete or archive it.</summary>
    public string AdminUserId { get; set; } = string.Empty;

    /// <summary>When the room was created, in UTC.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>An archived room stays readable, accepts no new messages, and is hidden until someone asks to see it.</summary>
    public bool IsArchived { get; set; }

    /// <summary>When the room was archived, in UTC. Null while it is open.</summary>
    public DateTime? ArchivedAtUtc { get; set; }

    /// <summary>The person who archived the room. Cleared when it is restored.</summary>
    public string? ArchivedByUserId { get; set; }

    /// <summary>Messages posted in the room. Deleting the room deletes them.</summary>
    public virtual ICollection<ChatMessage> Messages { get; set; } = [];
}

/// <summary>Maps a room. The tenant and name are unique together.</summary>
public class ChatRoomMap : IEntityTypeConfiguration<ChatRoom>
{
    /// <summary>Maps the room table, the unique tenant and name, and the UTC timestamps.</summary>
    /// <param name="builder">The builder for <see cref="ChatRoom"/>.</param>
    public void Configure(EntityTypeBuilder<ChatRoom> builder)
    {
        builder.ToTable(Constants.Tables.Rooms, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.TenantId).IsRequired().HasMaxLength(Constants.MaxLengths.TenantId).IsUnicode(false).HasDefaultValue(string.Empty);
        builder.Property(m => m.Name).IsRequired().HasMaxLength(Constants.MaxLengths.RoomName).IsUnicode(true);
        builder.Property(m => m.AdminUserId).IsRequired().HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.Property(m => m.CreatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.ArchivedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.ArchivedByUserId).HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.HasIndex(m => new { m.TenantId, m.Name }).IsUnique();
    }
}

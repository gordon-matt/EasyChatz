namespace EasyChatz.Data.Entities;

/// <summary>An unread notice for one recipient. Direct messages and room mentions both create one.</summary>
public class MessageNotification : BaseEntity<int>
{
    /// <summary>Host tenant key. Empty for a single-tenant host. Copied from the message so a badge query does not join.</summary>
    public string TenantId { get; set; } = string.Empty;

    /// <summary>The message this notice points at. Deleting that message deletes the notice.</summary>
    public int ChatMessageId { get; set; }

    /// <summary>The author of the message.</summary>
    public string FromUserId { get; set; } = string.Empty;

    /// <summary>The recipient.</summary>
    public string ToUserId { get; set; } = string.Empty;

    /// <summary>True once the recipient opens that conversation or that room.</summary>
    public bool IsRead { get; set; }

    /// <summary>Set when a host channel has taken this notice. Null while it is still waiting.</summary>
    public DateTime? DeliveredAtUtc { get; set; }

    /// <summary>When the notice was created, in UTC.</summary>
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    /// <summary>The message. Deleting it deletes this notice.</summary>
    public virtual ChatMessage Message { get; set; } = null!;
}

/// <summary>Maps an unread notice. Deleting the message deletes the notice.</summary>
public class MessageNotificationMap : IEntityTypeConfiguration<MessageNotification>
{
    /// <summary>Maps the notice table, the cascade from its message, and the unread lookup.</summary>
    /// <param name="builder">The builder for <see cref="MessageNotification"/>.</param>
    public void Configure(EntityTypeBuilder<MessageNotification> builder)
    {
        builder.ToTable(Constants.Tables.Notifications, Constants.Schema);
        builder.HasKey(m => m.Id);
        builder.Property(m => m.TenantId).IsRequired().HasMaxLength(Constants.MaxLengths.TenantId).IsUnicode(false).HasDefaultValue(string.Empty);
        builder.Property(m => m.FromUserId).IsRequired().HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.Property(m => m.ToUserId).IsRequired().HasMaxLength(Constants.MaxLengths.UserId).IsUnicode(false);
        builder.Property(m => m.CreatedAtUtc).HasConversion(UtcDateTimeConverter.Instance);
        builder.Property(m => m.DeliveredAtUtc).HasConversion(UtcDateTimeConverter.Instance);

        builder.HasOne(m => m.Message)
            .WithMany(m => m.Notifications)
            .HasForeignKey(m => m.ChatMessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(m => new { m.TenantId, m.ToUserId, m.FromUserId, m.IsRead });
        builder.HasIndex(m => new { m.IsRead, m.DeliveredAtUtc });
    }
}

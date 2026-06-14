using FinansYonetim.Core.Enums;

namespace FinansYonetim.Core.Entities;

public class AuditLog
{
    public long Id { get; set; }

    public string EntityName { get; set; } = string.Empty;

    public string EntityId { get; set; } = string.Empty;

    public AuditAction Action { get; set; }

    public string? OldValues { get; set; }

    public string? NewValues { get; set; }

    public int? UserId { get; set; }

    public AppUser? User { get; set; }

    public string? UserName { get; set; }

    public string? IpAddress { get; set; }

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
}

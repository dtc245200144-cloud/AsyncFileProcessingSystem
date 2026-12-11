
namespace Shared.Models;

public class JobStatusChangedEvent
{
    public Guid JobId { get; set; }

    public Guid FileId { get; set; }

    public string Status { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public DateTime UpdatedAtUtc { get; set; }
}


using System;

namespace Shared.Models;

public class JobInfo
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid FileId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public ProcessingType ProcessingType { get; set; }

    public JobStatus Status { get; set; } = JobStatus.Pending;

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string? ResultPath { get; set; }

    public string? ErrorMessage { get; set; }
}

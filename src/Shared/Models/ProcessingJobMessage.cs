
namespace Shared.Models;

public class ProcessingJobMessage
{
    public Guid JobId { get; set; }

    public Guid FileId { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ProcessingType { get; set; } = string.Empty;
}

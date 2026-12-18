
namespace Shared.Models;

public class UpdateJobStatusRequest
{
    public string Status { get; set; } = string.Empty;

    public string? ResultPath { get; set; }

    public string? ErrorMessage { get; set; }
}

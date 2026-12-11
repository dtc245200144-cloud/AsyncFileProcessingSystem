
using Shared.Models;

namespace FileAPI.Models;

public class CreateJobRequest
{
    public Guid FileId { get; set; }

    public ProcessingType? ProcessingType { get; set; }
}

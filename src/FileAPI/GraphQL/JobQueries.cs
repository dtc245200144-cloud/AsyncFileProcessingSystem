
using FileAPI.Services;
using Shared.Models;

namespace FileAPI.GraphQL;

public class JobQueries
{
    // 1. Lay danh sach Job
    public List<JobInfo> GetJobs(InMemoryStore store)
    {
        return store.GetJobs();
    }

    // 2. Tim Job theo ID
    public JobInfo? GetJobById(
        Guid id,
        InMemoryStore store)
    {
        return store.GetJob(id);
    }

    // 3. Tim thong tin file theo ID
    public UploadedFileInfo? GetFileById(
        Guid id,
        InMemoryStore store)
    {
        return store.GetFile(id);
    }
}

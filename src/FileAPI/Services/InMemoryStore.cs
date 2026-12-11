
using System.Collections.Concurrent;
using Shared.Models;

namespace FileAPI.Services;

public class InMemoryStore
{
    private readonly ConcurrentDictionary<Guid, UploadedFileInfo> _files = new();

    private readonly ConcurrentDictionary<Guid, JobInfo> _jobs = new();

    // Lưu thông tin tệp
    public void AddFile(UploadedFileInfo file)
    {
        _files[file.Id] = file;
    }

    // Tìm tệp theo ID
    public UploadedFileInfo? GetFile(Guid id)
    {
        return _files.TryGetValue(id, out var file) ? file : null;
    }

    // Lưu Job
    public void AddJob(JobInfo job)
    {
        _jobs[job.Id] = job;
    }

    // Tìm Job theo ID
    public JobInfo? GetJob(Guid id)
    {
        return _jobs.TryGetValue(id, out var job) ? job : null;
    }

    // Lấy danh sách Job
    public List<JobInfo> GetJobs()
    {
        return _jobs.Values
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();
    }
}

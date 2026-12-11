
using System.Collections.Concurrent;
using Shared.Models;

namespace FileAPI.Services;

public class InMemoryStore
{
    private readonly ConcurrentDictionary<Guid, UploadedFileInfo> _files = new();

    private readonly ConcurrentDictionary<Guid, JobInfo> _jobs = new();

    public void AddFile(UploadedFileInfo file)
    {
        _files[file.Id] = file;
    }

    public UploadedFileInfo? GetFile(Guid id)
    {
        return _files.TryGetValue(id, out var file) ? file : null;
    }

    public void AddJob(JobInfo job)
    {
        _jobs[job.Id] = job;
    }

    public JobInfo? GetJob(Guid id)
    {
        return _jobs.TryGetValue(id, out var job) ? job : null;
    }

    public List<JobInfo> GetJobs()
    {
        return _jobs.Values
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();
    }

    // Cap nhat trang thai Job
    public JobInfo? UpdateJobStatus(Guid id, JobStatus status)
    {
        if (!_jobs.TryGetValue(id, out var job))
        {
            return null;
        }

        job.Status = status;

        _jobs[id] = job;

        return job;
    }
}

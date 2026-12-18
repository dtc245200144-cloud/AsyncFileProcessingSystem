
using System.Collections.Concurrent;
using Shared.Models;

namespace FileAPI.Services;

public class InMemoryStore
{
    private readonly ConcurrentDictionary<Guid, UploadedFileInfo> _files = new();

    private readonly ConcurrentDictionary<Guid, JobInfo> _jobs = new();

    // Them thong tin file
    public void AddFile(UploadedFileInfo file)
    {
        _files[file.Id] = file;
    }

    // Tim file theo ID
    public UploadedFileInfo? GetFile(Guid id)
    {
        return _files.TryGetValue(id, out var file) ? file : null;
    }

    // Them Job
    public void AddJob(JobInfo job)
    {
        _jobs[job.Id] = job;
    }

    // Tim Job theo ID
    public JobInfo? GetJob(Guid id)
    {
        return _jobs.TryGetValue(id, out var job) ? job : null;
    }

    // Lay danh sach Job
    public List<JobInfo> GetJobs()
    {
        return _jobs.Values
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToList();
    }

    // Cap nhat trang thai Job va thong bao loi
    public JobInfo? UpdateJobStatus(
        Guid id,
        JobStatus status,
        string? errorMessage = null)
    {
        if (!_jobs.TryGetValue(id, out var job))
        {
            return null;
        }

        job.Status = status;
        job.ErrorMessage = errorMessage;

        _jobs[id] = job;

        return job;
    }

    // Cap nhat duong dan tep ket qua
    public UploadedFileInfo? UpdateFileResultPath(
        Guid fileId,
        string resultPath)
    {
        if (!_files.TryGetValue(fileId, out var file))
        {
            return null;
        }

        file.ResultPath = resultPath;

        _files[fileId] = file;

        return file;
    }
}

using FileAPI.GraphQL;
using System.Text.Json.Serialization;
using FileAPI.Hubs;
using FileAPI.Models;
using FileAPI.Services;
using Microsoft.AspNetCore.SignalR;
using Shared.Models;

var builder = WebApplication.CreateBuilder(args);

// Chuyen Enum thanh chuoi khi nhan va tra JSON
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter()
    );
});

// Dang ky Service
builder.Services.AddSingleton<InMemoryStore>();
// Dang ky RabbitMQ Producer
builder.Services.AddSingleton<RabbitMqPublisher>();

builder.Services.AddHostedService(
    provider => provider.GetRequiredService<RabbitMqPublisher>()
);
// Dang ky GraphQL Server
builder.AddGraphQL()
    .AddQueryType<JobQueries>();

// DANG KY SIGNALR
builder.Services.AddSignalR();

var app = builder.Build();

// Tao thu muc luu file
var uploadFolder = System.IO.Path.Combine(
    app.Environment.ContentRootPath,
    "uploads"
);

Directory.CreateDirectory(uploadFolder);

// API kiem tra Server
app.MapGet("/", () =>
{
    return Results.Ok(new
    {
        message = "File API dang hoat dong"
    });
});

// ========================================
// 1. POST /files
// Upload file
// ========================================

app.MapPost("/files", async (
    HttpRequest request,
    InMemoryStore store) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest(new
        {
            message = "Yeu cau phai dung multipart/form-data."
        });
    }

    var form = await request.ReadFormAsync();
    var file = form.Files.GetFile("file");

    if (file == null || file.Length == 0)
    {
        return Results.BadRequest(new
        {
            message = "Chua chon file hoac file rong."
        });
    }

    const long maxFileSize = 20 * 1024 * 1024;

    if (file.Length > maxFileSize)
    {
        return Results.BadRequest(new
        {
            message = "File khong duoc vuot qua 20 MB."
        });
    }

    var originalFileName = System.IO.Path.GetFileName(file.FileName);

    var fileId = Guid.NewGuid();

    var extension = System.IO.Path.GetExtension(originalFileName);

    var storedFileName = $"{fileId:N}{extension}";

    var fullPath = System.IO.Path.Combine(uploadFolder, storedFileName);

    await using (var stream = System.IO.File.Create(fullPath))
    {
        await file.CopyToAsync(stream);
    }

    var uploadedFile = new UploadedFileInfo
    {
        Id = fileId,
        OriginalFileName = originalFileName,
        StoredFileName = storedFileName,
        ContentType = string.IsNullOrWhiteSpace(file.ContentType)
            ? "application/octet-stream"
            : file.ContentType,
        SizeInBytes = file.Length,
        UploadedAtUtc = DateTime.UtcNow
    };

    store.AddFile(uploadedFile);

    return Results.Created($"/files/{fileId}", new
    {
        uploadedFile.Id,
        uploadedFile.OriginalFileName,
        uploadedFile.ContentType,
        uploadedFile.SizeInBytes,
        uploadedFile.UploadedAtUtc
    });
});

// ========================================
// 2. POST /jobs
// Tao Job va gui thong bao SignalR
// ========================================

app.MapPost("/jobs", async (
    CreateJobRequest request,
    InMemoryStore store,
    IHubContext<JobHub> hub) =>
{
    if (request.FileId == Guid.Empty)
    {
        return Results.BadRequest(new
        {
            message = "FileId khong hop le."
        });
    }

    if (request.ProcessingType is null ||
        !Enum.IsDefined(typeof(ProcessingType),
            request.ProcessingType.Value))
    {
        return Results.BadRequest(new
        {
            message = "Loai xu ly khong hop le."
        });
    }

    var file = store.GetFile(request.FileId);

    if (file == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay file."
        });
    }

    var job = new JobInfo
    {
        Id = Guid.NewGuid(),
        FileId = file.Id,
        OriginalFileName = file.OriginalFileName,
        ProcessingType = request.ProcessingType.Value,
        Status = JobStatus.Pending,
        CreatedAtUtc = DateTime.UtcNow
    };

    store.AddJob(job);

    // Gui thong bao Job vua duoc tao
    await hub.Clients.All.SendAsync(
        "JobStatusChanged",
        new JobStatusChangedEvent
        {
            JobId = job.Id,
            FileId = job.FileId,
            Status = "Pending",
            Message = "Yeu cau xu ly da duoc tiep nhan",
            UpdatedAtUtc = DateTime.UtcNow
        }
    );

    return Results.Created($"/jobs/{job.Id}", job);
});

// ========================================
// 3. GET /jobs/{id}
// Tra cuu Job theo ID
// ========================================

app.MapGet("/jobs/{id:guid}", (
    Guid id,
    InMemoryStore store) =>
{
    var job = store.GetJob(id);

    if (job == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay Job."
        });
    }

    return Results.Ok(job);
});

// ========================================
// 4. GET /jobs
// Lay danh sach Job
// ========================================

app.MapGet("/jobs", (InMemoryStore store) =>
{
    return Results.Ok(store.GetJobs());
});

// ========================================
// 5. GET /files/{id}/result
// Lay file ket qua
// ========================================


app.MapGet("/files/{id:guid}/result",
    (Guid id, InMemoryStore store) =>
{
    var file = store.GetFile(id);

    if (file == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay file."
        });
    }

    if (string.IsNullOrWhiteSpace(file.ResultPath) ||
        !System.IO.File.Exists(file.ResultPath))
    {
        return Results.NotFound(new
        {
            message = "Ket qua chua san sang. Worker se duoc tich hop sau."
        });
    }

    return Results.File(
        file.ResultPath,
        "application/zip",
        $"ket-qua-{file.OriginalFileName}.zip"
    );
});


// ========================================
// 6. POST /jobs/{id}/simulate
// Mo phong Worker thay doi trang thai Job
// ========================================

app.MapPost("/jobs/{id:guid}/simulate", async (
    Guid id,
    InMemoryStore store,
    IHubContext<JobHub> hub) =>
{
    var job = store.GetJob(id);

    if (job == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay Job."
        });
    }

    if (job.Status != JobStatus.Pending)
    {
        return Results.Conflict(new
        {
            message = "Job khong o trang thai Pending."
        });
    }

    // Chuyen sang Processing
    job = store.UpdateJobStatus(
        id,
        JobStatus.Processing
    )!;

    // Gui thong bao Processing
    await hub.Clients.All.SendAsync(
        "JobStatusChanged",
        new JobStatusChangedEvent
        {
            JobId = job.Id,
            FileId = job.FileId,
            Status = "Processing",
            Message = "Tep dang duoc xu ly",
            UpdatedAtUtc = DateTime.UtcNow
        }
    );

    // Gia lap qua trinh xu ly trong 2 giay
    await Task.Delay(2000);

    // Chuyen sang Completed
    job = store.UpdateJobStatus(
        id,
        JobStatus.Completed
    )!;

    // Gui thong bao Completed
    await hub.Clients.All.SendAsync(
        "JobStatusChanged",
        new JobStatusChangedEvent
        {
            JobId = job.Id,
            FileId = job.FileId,
            Status = "Completed",
            Message = "Xu ly tep thanh cong",
            UpdatedAtUtc = DateTime.UtcNow
        }
    );

    return Results.Ok(job);
});

// ========================================
// 7. SIGNALR HUB
// ========================================

app.MapHub<JobHub>("/jobHub");
app.MapGraphQL();

// ========================================
// API NOI BO DE WORKER CAP NHAT JOB
// ========================================

app.MapPost("/internal/jobs/{id:guid}/status", async (
    Guid id,
    UpdateJobStatusRequest request,
    InMemoryStore store,
    IHubContext<JobHub> hub) =>
{
    // Kiem tra trang thai
    if (!Enum.TryParse<JobStatus>(
        request.Status,
        true,
        out var status))
    {
        return Results.BadRequest(new
        {
            message = "Trang thai Job khong hop le."
        });
    }

    // Cap nhat Job
    var job = store.UpdateJobStatus(
        id,
        status,
        request.ErrorMessage
    );

    if (job == null)
    {
        return Results.NotFound(new
        {
            message = "Khong tim thay Job."
        });
    }

    // Cap nhat duong dan ket qua neu co
    if (!string.IsNullOrWhiteSpace(request.ResultPath))
    {
        store.UpdateFileResultPath(
            job.FileId,
            request.ResultPath
        );
    }

    // Gui thong bao SignalR
    await hub.Clients.All.SendAsync(
        "JobStatusChanged",
        new JobStatusChangedEvent
        {
            JobId = job.Id,
            FileId = job.FileId,
            Status = status.ToString(),
            Message = request.ErrorMessage ?? status switch
            {
                JobStatus.Processing => "Worker dang xu ly tep",
                JobStatus.Completed => "Xu ly tep thanh cong",
                JobStatus.Failed => "Xu ly tep that bai",
                _ => "Trang thai Job da thay doi"
            },
            UpdatedAtUtc = DateTime.UtcNow
        }
    );

    return Results.Ok(store.GetJob(id));
});


app.Run();

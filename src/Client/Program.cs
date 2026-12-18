
using Microsoft.AspNetCore.SignalR.Client;
using Shared.Models;
using System.Text;
using System.Text.Json;

Console.WriteLine("========================================");
Console.WriteLine(" KIEM THU RABBITMQ - HE THONG XU LY TEP");
Console.WriteLine("========================================");

const string baseUrl = "http://localhost:5080";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

// Cho Client doi ket qua cuoi cung tu Worker
var finalStatusReceived =
    new TaskCompletionSource<JobStatusChangedEvent>(
        TaskCreationOptions.RunContinuationsAsynchronously
    );

// Ket noi SignalR
await using var hub = new HubConnectionBuilder()
    .WithUrl($"{baseUrl}/jobHub")
    .WithAutomaticReconnect()
    .Build();

// Lang nghe thong bao tu FileAPI
hub.On<JobStatusChangedEvent>(
    "JobStatusChanged",
    update =>
    {
        Console.WriteLine("\n******** THONG BAO ********");
        Console.WriteLine($"Job ID: {update.JobId}");
        Console.WriteLine($"Trang thai: {update.Status}");
        Console.WriteLine($"Thong bao: {update.Message}");
        Console.WriteLine("***************************");

        if (update.Status is "Completed" or "Failed")
        {
            finalStatusReceived.TrySetResult(update);
        }
    }
);

try
{
    // 1. Ket noi SignalR
    Console.WriteLine("\n[1] Ket noi SignalR...");

    await hub.StartAsync();

    Console.WriteLine("SignalR ket noi thanh cong!");

    // 2. Tao tep kiem thu
    Console.WriteLine("\n[2] Tao tep kiem thu...");

    byte[] fileBytes = Encoding.UTF8.GetBytes(
        "Day la tep kiem thu RabbitMQ.\n" +
        "He thong se tiep nhan va nen tep nay thanh ZIP."
    );

    using var form = new MultipartFormDataContent();

    using var fileContent = new ByteArrayContent(fileBytes);

    fileContent.Headers.ContentType =
        new System.Net.Http.Headers.MediaTypeHeaderValue(
            "text/plain"
        );

    form.Add(fileContent, "file", "tep-rabbitmq.txt");

    // 3. Upload file
    Console.WriteLine("\n[3] Upload file...");

    using var uploadResponse = await httpClient.PostAsync(
        "/files",
        form
    );

    var uploadResult =
        await uploadResponse.Content.ReadAsStringAsync();

    uploadResponse.EnsureSuccessStatusCode();

    using var uploadJson = JsonDocument.Parse(uploadResult);

    Guid fileId = uploadJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine($"Upload thanh cong!");
    Console.WriteLine($"File ID: {fileId}");

    // 4. Tao Job va gui vao RabbitMQ
    Console.WriteLine("\n[4] Gui yeu cau xu ly Job...");

    var jobRequest = JsonSerializer.Serialize(new
    {
        fileId = fileId,
        processingType = "Delete"
    });

    using var jobContent = new StringContent(
        jobRequest,
        Encoding.UTF8,
        "application/json"
    );

    using var jobResponse = await httpClient.PostAsync(
        "/jobs",
        jobContent
    );

    var jobResult =
        await jobResponse.Content.ReadAsStringAsync();

    Console.WriteLine($"HTTP: {(int)jobResponse.StatusCode}");
    Console.WriteLine(jobResult);

    jobResponse.EnsureSuccessStatusCode();

    using var jobJson = JsonDocument.Parse(jobResult);

    Guid jobId = jobJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine($"Job ID: {jobId}");

    Console.WriteLine("\nJob da duoc dua vao RabbitMQ.");

    // 5. Cho Worker xu ly
    Console.WriteLine("\n[5] Dang cho Worker xu ly...");

    var finalUpdate = await finalStatusReceived.Task.WaitAsync(
        TimeSpan.FromSeconds(60)
    );

    Console.WriteLine($"\nTrang thai cuoi: {finalUpdate.Status}");

    if (finalUpdate.Status != "Completed")
    {
        throw new Exception(
            "Worker xu ly that bai: " + finalUpdate.Message
        );
    }

    // 6. Tra cuu lai Job
    Console.WriteLine("\n[6] Tra cuu Job...");

    using var detailResponse = await httpClient.GetAsync(
        $"/jobs/{jobId}"
    );

    var detailResult =
        await detailResponse.Content.ReadAsStringAsync();

    Console.WriteLine(detailResult);

    detailResponse.EnsureSuccessStatusCode();

    // 7. Tai tep ZIP ket qua
    Console.WriteLine("\n[7] Tai tep ZIP ket qua...");

    using var resultResponse = await httpClient.GetAsync(
        $"/files/{fileId}/result"
    );

    resultResponse.EnsureSuccessStatusCode();

    var resultBytes =
        await resultResponse.Content.ReadAsByteArrayAsync();

    var resultName = $"ket-qua-{jobId}.zip";

    await File.WriteAllBytesAsync(resultName, resultBytes);

    Console.WriteLine($"Da tai ket qua: {resultName}");
    Console.WriteLine($"Dung luong: {resultBytes.Length} bytes");

    Console.WriteLine("\n========================================");
    Console.WriteLine(" KIEM THU RABBITMQ THANH CONG!");
    Console.WriteLine(" FILE DA DUOC WORKER NEN THANH CONG!");
    Console.WriteLine("========================================");
}
catch (Exception ex)
{
    Console.WriteLine("\nCO LOI XAY RA:");
    Console.WriteLine(ex.Message);
}

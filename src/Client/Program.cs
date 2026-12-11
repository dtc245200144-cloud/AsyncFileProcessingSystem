

using Microsoft.AspNetCore.SignalR.Client;
using Shared.Models;
using System.Text;
using System.Text.Json;

Console.WriteLine("======================================");
Console.WriteLine(" KIEM THU SIGNALR THOI GIAN THUC");
Console.WriteLine("======================================");

// Dia chi Server
const string baseUrl = "http://localhost:5080";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

// Cho phep kiem tra da nhan duoc su kien Completed
var completedReceived = new TaskCompletionSource<bool>(
    TaskCreationOptions.RunContinuationsAsynchronously
);

// ======================================
// KET NOI SIGNALR
// ======================================

await using var hub = new HubConnectionBuilder()
    .WithUrl("http://localhost:5080/jobHub")
    .WithAutomaticReconnect()
    .Build();

// Lang nghe su kien tu Server
hub.On<JobStatusChangedEvent>("JobStatusChanged", update =>
{
    Console.WriteLine("\n******** THONG BAO SIGNALR ********");
    Console.WriteLine($"Job ID: {update.JobId}");
    Console.WriteLine($"Trang thai: {update.Status}");
    Console.WriteLine($"Thong bao: {update.Message}");
    Console.WriteLine($"Thoi gian: {update.UpdatedAtUtc}");
    Console.WriteLine("***********************************");

    if (update.Status == "Completed")
    {
        completedReceived.TrySetResult(true);
    }
});

// Thong bao khi mat ket noi va ket noi lai
hub.Reconnecting += error =>
{
    Console.WriteLine("SignalR dang ket noi lai...");
    return Task.CompletedTask;
};

hub.Reconnected += connectionId =>
{
    Console.WriteLine("SignalR da ket noi lai!");
    return Task.CompletedTask;
};

try
{
    // 1. Ket noi SignalR
    Console.WriteLine("\n[1] Dang ket noi SignalR...");

    await hub.StartAsync();

    Console.WriteLine("Da ket noi SignalR thanh cong!");

    // 2. Tao tep kiem thu
    Console.WriteLine("\n[2] Tao tep kiem thu...");

    byte[] fileBytes = Encoding.UTF8.GetBytes(
        "Day la tep kiem thu SignalR."
    );

    using var form = new MultipartFormDataContent();

    using var fileContent = new ByteArrayContent(fileBytes);

    fileContent.Headers.ContentType =
        new System.Net.Http.Headers.MediaTypeHeaderValue("text/plain");

    form.Add(fileContent, "file", "tep-signalr.txt");

    // 3. Upload file
    Console.WriteLine("\n[3] Upload file...");

    using var uploadResponse = await httpClient.PostAsync(
        "/files", form
    );

    var uploadResult =
        await uploadResponse.Content.ReadAsStringAsync();

    Console.WriteLine(uploadResult);

    uploadResponse.EnsureSuccessStatusCode();

    using var uploadJson = JsonDocument.Parse(uploadResult);

    Guid fileId = uploadJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine($"File ID: {fileId}");

    // 4. Tao Job
    Console.WriteLine("\n[4] Tao Job...");

    var jobRequest = JsonSerializer.Serialize(new
    {
        fileId = fileId,
        processingType = "Compress"
    });

    using var jobContent = new StringContent(
        jobRequest,
        Encoding.UTF8,
        "application/json"
    );

    using var jobResponse = await httpClient.PostAsync(
        "/jobs", jobContent
    );

    var jobResult =
        await jobResponse.Content.ReadAsStringAsync();

    Console.WriteLine(jobResult);

    jobResponse.EnsureSuccessStatusCode();

    using var jobJson = JsonDocument.Parse(jobResult);

    Guid jobId = jobJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine($"Job ID: {jobId}");

    // 5. Gia lap Worker thay doi trang thai
    Console.WriteLine("\n[5] Bat dau mo phong xu ly Job...");

    using var simulateResponse = await httpClient.PostAsync(
        $"/jobs/{jobId}/simulate", null
    );

    var simulateResult =
        await simulateResponse.Content.ReadAsStringAsync();

    Console.WriteLine($"HTTP: {(int)simulateResponse.StatusCode}");

    simulateResponse.EnsureSuccessStatusCode();

    // 6. Cho Client nhan thong bao Completed
    Console.WriteLine("\nDang cho thong bao SignalR...");

    await completedReceived.Task.WaitAsync(
        TimeSpan.FromSeconds(15)
    );

    // 7. Kiem tra trang thai cuoi cung
    Console.WriteLine("\n[6] Kiem tra Job sau xu ly...");

    using var detailResponse = await httpClient.GetAsync(
        $"/jobs/{jobId}"
    );

    Console.WriteLine(
        await detailResponse.Content.ReadAsStringAsync()
    );

    detailResponse.EnsureSuccessStatusCode();

    Console.WriteLine("\n======================================");
    Console.WriteLine(" KIEM THU SIGNALR THANH CONG!");
    Console.WriteLine(" CLIENT DA NHAN THONG BAO THOI GIAN THUC");
    Console.WriteLine("======================================");
}
catch (Exception ex)
{
    Console.WriteLine("\nCO LOI XAY RA:");
    Console.WriteLine(ex.Message);
}

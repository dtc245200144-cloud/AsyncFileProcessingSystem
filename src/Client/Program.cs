
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

Console.WriteLine("====================================");
Console.WriteLine(" KIEM THU HE THONG RESTFUL API");
Console.WriteLine("====================================");

using var client = new HttpClient
{
    BaseAddress = new Uri("http://localhost:5080")
};

try
{
    // ==================================
    // 1. KIEM TRA SERVER
    // ==================================

    Console.WriteLine("\n[1] Kiem tra ket noi Server");

    using var serverResponse = await client.GetAsync("/");
    Console.WriteLine($"HTTP: {(int)serverResponse.StatusCode}");
    Console.WriteLine(await serverResponse.Content.ReadAsStringAsync());

    serverResponse.EnsureSuccessStatusCode();

    // ==================================
    // 2. POST /files - UPLOAD FILE
    // ==================================

    Console.WriteLine("\n[2] POST /files - Tai tep len");

    // Tao noi dung tep kiem thu ngay trong code
    byte[] fileBytes = Encoding.UTF8.GetBytes(
        "Day la tep kiem thu he thong xu ly tep bat dong bo."
    );

    using var form = new MultipartFormDataContent();

    using var fileContent = new ByteArrayContent(fileBytes);

    fileContent.Headers.ContentType =
        new MediaTypeHeaderValue("text/plain");

    form.Add(fileContent, "file", "tep-kiem-thu.txt");

    using var uploadResponse = await client.PostAsync("/files", form);

    var uploadResult =
        await uploadResponse.Content.ReadAsStringAsync();

    Console.WriteLine($"HTTP: {(int)uploadResponse.StatusCode}");
    Console.WriteLine(uploadResult);

    uploadResponse.EnsureSuccessStatusCode();

    using var uploadJson = JsonDocument.Parse(uploadResult);

    Guid fileId = uploadJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine($"FILE ID: {fileId}");

    // ==================================
    // 3. POST /jobs - TAO JOB
    // ==================================

    Console.WriteLine("\n[3] POST /jobs - Tao cong viec");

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

    using var jobResponse = await client.PostAsync(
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

    Console.WriteLine($"JOB ID: {jobId}");

    // ==================================
    // 4. GET /jobs - DANH SACH JOB
    // ==================================

    Console.WriteLine("\n[4] GET /jobs - Danh sach cong viec");

    using var listResponse = await client.GetAsync("/jobs");

    Console.WriteLine($"HTTP: {(int)listResponse.StatusCode}");
    Console.WriteLine(await listResponse.Content.ReadAsStringAsync());

    listResponse.EnsureSuccessStatusCode();

    // ==================================
    // 5. GET /jobs/{id} - CHI TIET JOB
    // ==================================

    Console.WriteLine("\n[5] GET /jobs/{id} - Chi tiet cong viec");

    using var detailResponse = await client.GetAsync(
        $"/jobs/{jobId}"
    );

    Console.WriteLine($"HTTP: {(int)detailResponse.StatusCode}");
    Console.WriteLine(await detailResponse.Content.ReadAsStringAsync());

    detailResponse.EnsureSuccessStatusCode();

    // ==================================
    // 6. GET /files/{id}/result
    // ==================================

    Console.WriteLine("\n[6] GET /files/{id}/result");

    using var resultResponse = await client.GetAsync(
        $"/files/{fileId}/result"
    );

    Console.WriteLine($"HTTP: {(int)resultResponse.StatusCode}");

    if (resultResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
    {
        Console.WriteLine(
            "Chua co tep ket qua. Day la ket qua mong doi vi Worker chua duoc tich hop."
        );
    }
    else
    {
        Console.WriteLine(
            await resultResponse.Content.ReadAsStringAsync()
        );
    }

    // ==================================
    // KET THUC KIEM THU
    // ==================================

    Console.WriteLine("\n====================================");
    Console.WriteLine(" DA HOAN THANH KIEM THU REST API");
    Console.WriteLine("====================================");
}
catch (HttpRequestException ex)
{
    Console.WriteLine("LOI KET NOI SERVER!");
    Console.WriteLine(ex.Message);
}
catch (Exception ex)
{
    Console.WriteLine("CO LOI XAY RA!");
    Console.WriteLine(ex.Message);
}


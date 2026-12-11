

using System.Text;
using System.Text.Json;

Console.WriteLine("======================================");
Console.WriteLine(" KIEM THU GRAPHQL CLIENT");
Console.WriteLine("======================================");

const string baseUrl = "http://localhost:5080";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(baseUrl)
};

try
{
    // ==================================
    // 1. TAO FILE KIEM THU
    // ==================================

    Console.WriteLine("\n[1] Tao tep kiem thu");

    byte[] fileBytes = Encoding.UTF8.GetBytes(
        "Day la tep kiem thu GraphQL."
    );

    using var form = new MultipartFormDataContent();

    using var fileContent = new ByteArrayContent(fileBytes);

    form.Add(fileContent, "file", "tep-graphql.txt");

    // Upload file qua REST API de tao du lieu kiem thu
    using var uploadResponse = await httpClient.PostAsync(
        "/files", form
    );

    var uploadResult =
        await uploadResponse.Content.ReadAsStringAsync();

    uploadResponse.EnsureSuccessStatusCode();

    using var uploadJson = JsonDocument.Parse(uploadResult);

    Guid fileId = uploadJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine("Upload file thanh cong!");
    Console.WriteLine($"File ID: {fileId}");

    // ==================================
    // 2. TAO JOB
    // ==================================

    Console.WriteLine("\n[2] Tao Job");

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

    jobResponse.EnsureSuccessStatusCode();

    using var jobJson = JsonDocument.Parse(jobResult);

    Guid jobId = jobJson.RootElement
        .GetProperty("id").GetGuid();

    Console.WriteLine("Tao Job thanh cong!");
    Console.WriteLine($"Job ID: {jobId}");

    // ==================================
    // 3. GRAPHQL QUERY - DANH SACH JOB
    // ==================================

    Console.WriteLine("\n[3] GRAPHQL - DANH SACH JOB");

    string queryJobs = """
    query {
        jobs {
            id
            fileId
            originalFileName
            processingType
            status
            createdAtUtc
        }
    }
    """;

    await ExecuteGraphQLAsync(
        httpClient,
        queryJobs
    );

    // ==================================
    // 4. GRAPHQL QUERY - CHI TIET JOB
    // ==================================

    Console.WriteLine("\n[4] GRAPHQL - CHI TIET JOB");

    string queryJobById = """
    query LayChiTietJob($id: UUID!) {
        jobById(id: $id) {
            id
            fileId
            originalFileName
            processingType
            status
            createdAtUtc
            resultPath
            errorMessage
        }
    }
    """;

    await ExecuteGraphQLAsync(
        httpClient,
        queryJobById,
        new { id = jobId }
    );

    // ==================================
    // 5. GRAPHQL QUERY - THONG TIN FILE
    // ==================================

    Console.WriteLine("\n[5] GRAPHQL - THONG TIN FILE");

    string queryFileById = """
    query LayThongTinFile($id: UUID!) {
        fileById(id: $id) {
            id
            originalFileName
            storedFileName
            contentType
            sizeInBytes
            uploadedAtUtc
        }
    }
    """;

    await ExecuteGraphQLAsync(
        httpClient,
        queryFileById,
        new { id = fileId }
    );

    Console.WriteLine("\n======================================");
    Console.WriteLine(" KIEM THU GRAPHQL THANH CONG!");
    Console.WriteLine("======================================");
}
catch (Exception ex)
{
    Console.WriteLine("\nLOI GRAPHQL CLIENT:");
    Console.WriteLine(ex.Message);
}


// ======================================
// HAM GUI GRAPHQL REQUEST
// ======================================

static async Task ExecuteGraphQLAsync(
    HttpClient httpClient,
    string query,
    object? variables = null)
{
    var request = JsonSerializer.Serialize(new
    {
        query,
        variables
    });

    using var content = new StringContent(
        request,
        Encoding.UTF8,
        "application/json"
    );

    using var response = await httpClient.PostAsync(
        "/graphql",
        content
    );

    var result = await response.Content.ReadAsStringAsync();

    Console.WriteLine($"HTTP: {(int)response.StatusCode}");

    response.EnsureSuccessStatusCode();

    using var json = JsonDocument.Parse(result);

    if (json.RootElement.TryGetProperty("errors", out var errors))
    {
        throw new Exception(
            "GraphQL tra ve loi: " + errors.GetRawText()
        );
    }

    Console.WriteLine(
        JsonSerializer.Serialize(
            json.RootElement,
            new JsonSerializerOptions
            {
                WriteIndented = true
            }
        )
    );
}

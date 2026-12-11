
using Grpc.Net.Client;
using GrpcService;

Console.WriteLine("======================================");
Console.WriteLine(" KIEM THU HE THONG gRPC");
Console.WriteLine("======================================");

// Dia chi gRPC Server
const string serverAddress = "https://localhost:7042";

try
{
    // Tao kenh ket noi
    using var channel = GrpcChannel.ForAddress(serverAddress);

    // Tao gRPC Client
    var client = new FileProcessing.FileProcessingClient(channel);

    // ==================================
    // 1. LAY THONG TIN SERVER
    // ==================================

    Console.WriteLine("\n[1] Lay thong tin gRPC Server");

    var info = await client.GetServiceInfoAsync(
        new EmptyRequest()
    );

    Console.WriteLine($"Ten dich vu: {info.ServiceName}");
    Console.WriteLine($"Phien ban: {info.Version}");
    Console.WriteLine($"Thong bao: {info.Message}");

    // ==================================
    // 2. GUI YEU CAU XU LY TEP
    // ==================================

    Console.WriteLine("\n[2] Gui yeu cau xu ly tep");

    var request = new ValidateProcessingRequest
    {
        FileName = "anh-kiem-thu.jpg",
        ProcessingType = "Compress"
    };

    var response = await client.ValidateProcessingAsync(request);

    Console.WriteLine($"Chap nhan: {response.Accepted}");
    Console.WriteLine($"Request ID: {response.RequestId}");
    Console.WriteLine($"Ten tep: {response.FileName}");
    Console.WriteLine($"Loai xu ly: {response.ProcessingType}");
    Console.WriteLine($"Thong bao: {response.Message}");

    // ==================================
    // 3. KIEM THU YEU CAU KHONG HOP LE
    // ==================================

    Console.WriteLine("\n[3] Kiem thu loai xu ly khong hop le");

    var invalidRequest = new ValidateProcessingRequest
    {
        FileName = "anh-test.jpg",
        ProcessingType = "Delete"
    };

    var invalidResponse = await client.ValidateProcessingAsync(
        invalidRequest
    );

    Console.WriteLine($"Chap nhan: {invalidResponse.Accepted}");
    Console.WriteLine($"Thong bao: {invalidResponse.Message}");

    Console.WriteLine("\n======================================");
    Console.WriteLine(" KIEM THU gRPC HOAN TAT!");
    Console.WriteLine("======================================");
}
catch (Exception ex)
{
    Console.WriteLine("\nLOI gRPC CLIENT:");
    Console.WriteLine(ex.Message);
}


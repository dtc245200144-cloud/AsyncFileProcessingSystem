
using Grpc.Core;
using GrpcService;

namespace GrpcService.Services;

public class FileProcessingService : FileProcessing.FileProcessingBase
{
    // Cac loai xu ly duoc ho tro
    private static readonly HashSet<string> SupportedTypes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "Compress",
            "CreateThumbnail",
            "ConvertFormat"
        };

    // 1. Lay thong tin dich vu
    public override Task<ServiceInfoReply> GetServiceInfo(
        EmptyRequest request,
        ServerCallContext context)
    {
        var response = new ServiceInfoReply
        {
            ServiceName = "File Processing gRPC Service",
            Version = "1.0",
            Message = "gRPC Server dang hoat dong"
        };

        return Task.FromResult(response);
    }

    // 2. Kiem tra yeu cau xu ly tep
    public override Task<ValidateProcessingReply> ValidateProcessing(
        ValidateProcessingRequest request,
        ServerCallContext context)
    {
        // Kiem tra ten tep
        if (string.IsNullOrWhiteSpace(request.FileName))
        {
            return Task.FromResult(new ValidateProcessingReply
            {
                Accepted = false,
                Message = "Ten tep khong duoc de trong"
            });
        }

        // Kiem tra loai xu ly
        if (!SupportedTypes.Contains(request.ProcessingType))
        {
            return Task.FromResult(new ValidateProcessingReply
            {
                Accepted = false,
                Message = "Loai xu ly khong duoc ho tro",
                FileName = System.IO.Path.GetFileName(request.FileName),
                ProcessingType = request.ProcessingType
            });
        }

        var safeFileName =
            System.IO.Path.GetFileName(request.FileName);

        var response = new ValidateProcessingReply
        {
            Accepted = true,
            RequestId = Guid.NewGuid().ToString(),
            FileName = safeFileName,
            ProcessingType = request.ProcessingType,
            Message = "Yeu cau da duoc gRPC Server tiep nhan"
        };

        return Task.FromResult(response);
    }
}

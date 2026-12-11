
using GrpcService.Services;

var builder = WebApplication.CreateBuilder(args);

// Dang ky gRPC Server
builder.Services.AddGrpc();

var app = builder.Build();

// Dang ky dich vu gRPC
app.MapGrpcService<FileProcessingService>();

// Kiem tra Server
app.MapGet("/", () =>
    "File Processing gRPC Server dang hoat dong."
);

app.Run();

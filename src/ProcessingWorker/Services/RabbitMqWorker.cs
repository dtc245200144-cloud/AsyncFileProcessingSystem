
using System.IO.Compression;
using System.Net.Http.Json;
using System.Text.Json;
using ProcessingWorker;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Models;

namespace ProcessingWorker.Services;

public class RabbitMqWorker : BackgroundService
{
    private const string QueueName = "file_processing_queue";

    private readonly ILogger<RabbitMqWorker> _logger;
    private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;

    public RabbitMqWorker(
        ILogger<RabbitMqWorker> logger,
        IConfiguration configuration,
        IHttpClientFactory httpClientFactory)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClientFactory = httpClientFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        // Cau hinh ket noi RabbitMQ
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMq:Host"] ?? "localhost",

            Port = int.TryParse(
                _configuration["RabbitMq:Port"],
                out var port
            ) ? port : 5672,

            UserName = _configuration["RabbitMq:User"] ?? "guest",
            Password = _configuration["RabbitMq:Password"] ?? "guest",

            ClientProvidedName = "ProcessingWorker-Consumer"
        };

        // Tao Connection
        await using var connection =
            await factory.CreateConnectionAsync();

        // Tao Channel
        await using var channel =
            await connection.CreateChannelAsync();

        // Khai bao Queue
        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        // Moi Worker chi nhan mot Job chua xu ly xong
        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false
        );

        _logger.LogInformation(
            "ProcessingWorker da ket noi RabbitMQ."
        );

        // Tao Consumer
        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            // Copy du lieu message truoc khi xu ly bat dong bo
            var body = ea.Body.ToArray();

            ProcessingJobMessage? message = null;

            try
            {
                // Giai ma JSON
                message = JsonSerializer.Deserialize<ProcessingJobMessage>(
                    body
                );

                if (message == null)
                {
                    throw new Exception("Message khong hop le.");
                }

                _logger.LogInformation(
                    "Nhan Job {JobId}",
                    message.JobId
                );

                // Cap nhat Processing
                await UpdateJobStatusAsync(
                    message,
                    "Processing"
                );

                _logger.LogInformation(
                    "Dang xu ly tep {FileName}",
                    message.OriginalFileName
                );

                // Xu ly tep
                var resultPath = await Task.Run(
                    () => CompressFile(message),
                    stoppingToken
                );

                // Cap nhat Completed
                await UpdateJobStatusAsync(
                    message,
                    "Completed",
                    resultPath
                );

                _logger.LogInformation(
                    "Da xu ly thanh cong Job {JobId}",
                    message.JobId
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Xu ly Job that bai."
                );

                // Cap nhat Failed neu co the xac dinh Job
                if (message != null)
                {
                    try
                    {
                        await UpdateJobStatusAsync(
                            message,
                            "Failed",
                            errorMessage: ex.Message
                        );
                    }
                    catch (Exception updateError)
                    {
                        _logger.LogError(
                            updateError,
                            "Khong the cap nhat trang thai Failed."
                        );
                    }
                }
            }
            finally
            {
                // Xac nhan da xu ly message
                await channel.BasicAckAsync(
                    deliveryTag: ea.DeliveryTag,
                    multiple: false
                );
            }
        };

        // Bat dau lang nghe Queue
        await channel.BasicConsumeAsync(
            queue: QueueName,
            autoAck: false,
            consumer: consumer
        );

        _logger.LogInformation(
            "ProcessingWorker dang doi Job tu RabbitMQ..."
        );

        // Giu Worker chay cho den khi dung
        await Task.Delay(
            Timeout.Infinite,
            stoppingToken
        );
    }

    // =====================================
    // NEN FILE THANH ZIP
    // =====================================

    private static string CompressFile(
        ProcessingJobMessage message)
    {
        if (!File.Exists(message.FilePath))
        {
            throw new FileNotFoundException(
                "Khong tim thay tep goc.",
                message.FilePath
            );
        }

        if (!string.Equals(
            message.ProcessingType,
            "Compress",
            StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException(
                "Worker hien tai chi ho tro Compress."
            );
        }

        // Thu muc chua file goc
        var sourceDirectory =
            Path.GetDirectoryName(message.FilePath)
            ?? Directory.GetCurrentDirectory();

        // Tao thu muc ket qua
        var resultDirectory = Path.Combine(
            sourceDirectory,
            "results"
        );

        Directory.CreateDirectory(resultDirectory);

        // Duong dan file ZIP
        var resultPath = Path.Combine(
            resultDirectory,
            $"{message.JobId}.zip"
        );

        if (File.Exists(resultPath))
        {
            File.Delete(resultPath);
        }

        using (var archive = ZipFile.Open(resultPath, ZipArchiveMode.Create))
{
    archive.CreateEntryFromFile(
        message.FilePath,
        Path.GetFileName(message.FilePath),
        CompressionLevel.Optimal
    );
}

        return resultPath;
    }

    // =====================================
    // GUI TRANG THAI VE FILE API
    // =====================================

    private async Task UpdateJobStatusAsync(
        ProcessingJobMessage message,
        string status,
        string? resultPath = null,
        string? errorMessage = null)
    {
        var client = _httpClientFactory.CreateClient("FileApi");

        var request = new UpdateJobStatusRequest
        {
            Status = status,
            ResultPath = resultPath,
            ErrorMessage = errorMessage
        };

        using var response = await client.PostAsJsonAsync(
            $"/internal/jobs/{message.JobId}/status",
            request
        );

        response.EnsureSuccessStatusCode();
    }
}


using System.Text.Json;
using RabbitMQ.Client;
using Shared.Models;

namespace FileAPI.Services;

public sealed class RabbitMqPublisher : IHostedService
{
    public const string QueueName = "file_processing_queue";

    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqPublisher> _logger;

    private IConnection? _connection;
    private IChannel? _channel;

    private readonly SemaphoreSlim _publishLock = new(1, 1);

    public RabbitMqPublisher(
        IConfiguration configuration,
        ILogger<RabbitMqPublisher> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    // Ket noi RabbitMQ khi FileAPI khoi dong
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var factory = new ConnectionFactory
        {
            HostName = _configuration["RabbitMq:Host"] ?? "localhost",
            Port = int.TryParse(
                _configuration["RabbitMq:Port"],
                out var port
            ) ? port : 5672,

            UserName = _configuration["RabbitMq:User"] ?? "guest",
            Password = _configuration["RabbitMq:Password"] ?? "guest",

            ClientProvidedName = "FileAPI-Producer"
        };

        _connection = await factory.CreateConnectionAsync();

        _channel = await _connection.CreateChannelAsync();

        // Tao Queue
        await _channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false
        );

        _logger.LogInformation(
            "FileAPI da ket noi RabbitMQ va san sang gui Job."
        );
    }

    // Gui Job vao Queue
    public async Task PublishAsync(
        ProcessingJobMessage message,
        CancellationToken cancellationToken = default)
    {
        if (_channel == null)
        {
            throw new InvalidOperationException(
                "RabbitMQ Publisher chua duoc khoi tao."
            );
        }

        var body = JsonSerializer.SerializeToUtf8Bytes(message);

       var properties = new BasicProperties
{
    ContentType = "application/json",
    DeliveryMode = DeliveryModes.Persistent
};

        await _publishLock.WaitAsync(cancellationToken);

        try
        {
            await _channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: QueueName,
                mandatory: true,
                basicProperties: properties,
                body: body
            );
        }
        finally
        {
            _publishLock.Release();
        }

        _logger.LogInformation(
            "Da gui Job {JobId} vao RabbitMQ.",
            message.JobId
        );
    }

    // Dong ket noi khi FileAPI dung
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _publishLock.WaitAsync(cancellationToken);

        try
        {
            if (_channel != null)
            {
                await _channel.DisposeAsync();
                _channel = null;
            }

            if (_connection != null)
            {
                await _connection.DisposeAsync();
                _connection = null;
            }
        }
        finally
        {
            _publishLock.Release();
        }
    }
}

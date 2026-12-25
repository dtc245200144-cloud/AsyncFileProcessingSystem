
using System.Collections.Concurrent;
using System.Text;
using System.Text.Json;
using EventContracts;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

var hostName = Environment.GetEnvironmentVariable("RabbitMQ__HostName") ?? "localhost";

// Lấy pattern từ tham số dòng lệnh
var bindingPattern = args.Length > 0 ? args[0] : "order.*";

var factory = new ConnectionFactory
{
    HostName = hostName
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// 1. Khai báo Topic Exchange
await channel.ExchangeDeclareAsync(
    exchange: EventNames.Exchange,
    type: ExchangeType.Topic,
    durable: true,
    autoDelete: false,
    arguments: null
);

// 2. Tạo queue riêng cho Subscriber
var queueName = $"demo.subscriber.{bindingPattern
    .Replace("*", "star")
    .Replace("#", "hash")}";

await channel.QueueDeclareAsync(
    queue: queueName,
    durable: false,
    exclusive: true,
    autoDelete: true,
    arguments: null
);

// 3. Bind queue vào Exchange
await channel.QueueBindAsync(
    queue: queueName,
    exchange: EventNames.Exchange,
    routingKey: bindingPattern,
    arguments: null
);

Console.WriteLine("=== EVENT SUBSCRIBER ===");
Console.WriteLine($"Exchange: {EventNames.Exchange}");
Console.WriteLine($"Pattern: {bindingPattern}");
Console.WriteLine($"Queue: {queueName}");

// Lưu EventId đã xử lý
var processedIds = new ConcurrentDictionary<string, byte>();

var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (_, eventArgs) =>
{
    var json = Encoding.UTF8.GetString(eventArgs.Body.Span);

    var evt = JsonSerializer.Deserialize<DemoEvent>(json);

    if (evt is null)
    {
        await channel.BasicNackAsync(
            eventArgs.DeliveryTag,
            multiple: false,
            requeue: false
        );

        return;
    }

    // Kiểm tra sự kiện trùng lặp
    if (!processedIds.TryAdd(evt.EventId, 0))
    {
        Console.WriteLine($"Bo qua su kien trung lap: {evt.EventId}");

        await channel.BasicAckAsync(
            eventArgs.DeliveryTag,
            multiple: false
        );

        return;
    }

    Console.WriteLine();
    Console.WriteLine("=== NHAN DUOC SU KIEN ===");
    Console.WriteLine($"Event ID: {evt.EventId}");
    Console.WriteLine($"Event Type: {evt.EventType}");
    Console.WriteLine($"Version: {evt.Version}");
    Console.WriteLine($"Message: {evt.Message}");
    Console.WriteLine($"Timestamp: {evt.Timestamp}");

    await Task.Delay(500);

    // Xác nhận đã xử lý xong
    await channel.BasicAckAsync(
        eventArgs.DeliveryTag,
        multiple: false
    );

    Console.WriteLine("Da ACK su kien!");
};

// 4. Bắt đầu nhận sự kiện
await channel.BasicConsumeAsync(
    queue: queueName,
    autoAck: false,
    consumer: consumer
);

Console.WriteLine();
Console.WriteLine("Dang lang nghe su kien...");
Console.WriteLine("Nhan Ctrl+C de dung.");

await Task.Delay(Timeout.InfiniteTimeSpan);


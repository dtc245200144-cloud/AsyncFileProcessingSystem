
using System.Text;
using System.Text.Json;
using EventContracts;
using RabbitMQ.Client;

var factory = new ConnectionFactory
{
    HostName = Environment.GetEnvironmentVariable("RabbitMQ__HostName") ?? "localhost"
};

await using var connection = await factory.CreateConnectionAsync();
await using var channel = await connection.CreateChannelAsync();

// Khai báo Topic Exchange
await channel.ExchangeDeclareAsync(
    exchange: EventNames.Exchange,
    type: ExchangeType.Topic,
    durable: true,
    autoDelete: false,
    arguments: null
);

Console.WriteLine("=== EVENT PUBLISHER ===");
Console.WriteLine("1. order.created");
Console.WriteLine("2. order.paid");
Console.WriteLine("3. user.registered");
Console.WriteLine("4. user.updated");
Console.WriteLine("5. order.created.v2");

Console.Write("Chon su kien: ");
var choice = Console.ReadLine();

var (routingKey, message) = choice switch
{
    "1" => (RoutingKeys.OrderCreated, "Don hang DH001 tri gia 500000 VND da duoc tao"),
    "2" => (RoutingKeys.OrderPaid, "Don hang da thanh toan"),
    "3" => (RoutingKeys.UserRegistered, "Nguoi dung moi dang ky"),
    "4" => (RoutingKeys.UserUpdated, "Thong tin nguoi dung da cap nhat"),
    "5" => ("order.created.v2", "Don hang moi duoc tao - phien ban 2"),
    _ => ("order.created", "Su kien mac dinh")
};

// Tạo Event
var evt = new DemoEvent(
    EventId: Guid.NewGuid().ToString(),
    EventType: routingKey,
    Message: message,
    Version: "1.0",
    Timestamp: DateTimeOffset.UtcNow
);

// Chuyển Event thành JSON
var body = Encoding.UTF8.GetBytes(
    JsonSerializer.Serialize(evt)
);

// Thiết lập thuộc tính thông điệp
var properties = new BasicProperties
{
    ContentType = "application/json",
    MessageId = evt.EventId,
    Type = evt.EventType,
    Persistent = true
};

// Publish lên Topic Exchange
await channel.BasicPublishAsync(
    exchange: EventNames.Exchange,
    routingKey: routingKey,
    mandatory: false,
    basicProperties: properties,
    body: body
);

Console.WriteLine();
Console.WriteLine("Da phat su kien thanh cong!");
Console.WriteLine($"Exchange: {EventNames.Exchange}");
Console.WriteLine($"Routing key: {routingKey}");
Console.WriteLine($"Event ID: {evt.EventId}");
Console.WriteLine($"Noi dung: {message}");


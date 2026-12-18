
using ProcessingWorker.Services;

var builder = Host.CreateApplicationBuilder(args);

// Dang ky HttpClient de Worker goi FileAPI
builder.Services.AddHttpClient("FileApi", client =>
{
    var baseUrl =
        builder.Configuration["FileApi:BaseUrl"]
        ?? "http://localhost:5080";

    client.BaseAddress = new Uri(baseUrl);
});

// Dang ky RabbitMQ Consumer
builder.Services.AddHostedService<RabbitMqWorker>();

var host = builder.Build();

host.Run();

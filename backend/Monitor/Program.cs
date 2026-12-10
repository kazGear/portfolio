using Monitor.Worker;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<MetricWorker>();
builder.Services.AddHostedService<EventWorker>();

var host = builder.Build();

host.Run();
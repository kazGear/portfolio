using CSLib.Database;
using Monitor.Collector;
using Monitor.Collector.System;
using Monitor.Collector.WebServer;
using Monitor.Worker;
using PerformanceStatistics;
using CSLib.Database;

var builder = Host.CreateApplicationBuilder(args);
var configuration = builder.Configuration;

// DI�o�^
Console.WriteLine($"conf: {configuration}");
builder.Services.AddSingleton<IDatabase>(
    _ => new PostgreSQL(ConnectionString.Get(configuration))
    );
builder.Services.AddSingleton<IPerformanceStatistics>(
    _ => PerformanceStatisticsFactory.Create()
    );
builder.Services.AddSingleton<HttpClient>();
builder.Services.AddTransient<IMetricCollector, Cpu>();
builder.Services.AddTransient<IMetricCollector, Memory>();
builder.Services.AddTransient<IMetricCollector, Disk>();
builder.Services.AddTransient<IMetricCollector, Swap>();
builder.Services.AddTransient<IMetricCollector, Network>();
builder.Services.AddTransient<IMetricCollector, Process>();

builder.Services.AddTransient<IMetricCollector, GarbageCollection>();

builder.Services.AddTransient<IMetricCollector, Postgres>();

var nginxEnabled = configuration.GetValue<bool>("Nginx:Enabled");
if (nginxEnabled)
{
    builder.Services.AddSingleton<IMetricCollector, Nginx>();
}

builder.Services.AddHostedService<MetricWorker>();
builder.Services.AddHostedService<EventWorker>();

var host = builder.Build();

host.Run();
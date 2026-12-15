using CSLib.Database;
using Monitor.Collector;
using Monitor.Collector.Database;
using Monitor.Collector.Dotnet;
using Monitor.Collector.Docker;
using Monitor.Collector.System;
using Monitor.Collector.WebServer;
using Monitor.Worker;
using PerformanceStatistics;

var builder = Host.CreateApplicationBuilder(args);
var configuration = builder.Configuration;

// DI登録
Console.WriteLine($"conf: {configuration}");
builder.Services.AddSingleton<HttpClient>();

builder.Services.AddSingleton<IDatabase>(
    _ => new PostgreSQL(ConnectionString.Get(configuration))
    );

var nginxEnabled = configuration.GetValue<bool>("Monitor:Nginx:Enabled");
if (nginxEnabled)
{
    builder.Services.AddSingleton<IMetricCollector, Nginx>();
}

var dockerEnabled = configuration.GetValue<bool>("Monitor:Docker:Enabled");
if (dockerEnabled)
{
    builder.Services.AddSingleton<DockerEngineClient>();
    builder.Services.AddTransient<IMetricCollector, ContainerStats>();
}

// 確実にホストのデータを取れる場合に有効化する
var systemEnabled = configuration.GetValue<bool>("Monitor:System:Enabled");
if (systemEnabled)
{
    builder.Services.AddSingleton<IPerformanceStatistics>(
        _ => PerformanceStatisticsFactory.Create()
        );

    builder.Services.AddTransient<IMetricCollector, Cpu>();
    builder.Services.AddTransient<IMetricCollector, Memory>();
    builder.Services.AddTransient<IMetricCollector, Disk>();
    builder.Services.AddTransient<IMetricCollector, Swap>();
    builder.Services.AddTransient<IMetricCollector, Process>();

    var systemNetworkEnabled = configuration.GetValue<bool>("Monitor:System:NetworkEnabled");
    if (systemNetworkEnabled)
    {
        builder.Services.AddTransient<IMetricCollector, Network>();
    }
}

builder.Services.AddTransient<IMetricCollector, GarbageCollection>();
builder.Services.AddTransient<IMetricCollector, Runtime>();
builder.Services.AddTransient<IMetricCollector, Postgres>();

builder.Services.AddHostedService<MetricWorker>();
builder.Services.AddHostedService<EventWorker>();

var host = builder.Build();

host.Run();

using Monitor.Collector;
using Monitor.Collector.System;
using Monitor.Worker;
using PerformanceStatistics;

var builder = Host.CreateApplicationBuilder(args);

// DI“o˜^
builder.Services.AddSingleton<IPerformanceStatistics>(
    _ => PerformanceStatisticsFactory.Create()
    );
builder.Services.AddTransient<IMetricCollector, Cpu>();
builder.Services.AddTransient<IMetricCollector, Memory>();
builder.Services.AddTransient<IMetricCollector, Disk>();
builder.Services.AddTransient<IMetricCollector, Swap>();
builder.Services.AddTransient<IMetricCollector, Network>();
builder.Services.AddTransient<IMetricCollector, Process>();

builder.Services.AddHostedService<MetricWorker>();
builder.Services.AddHostedService<EventWorker>();

var host = builder.Build();

host.Run();
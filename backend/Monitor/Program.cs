using Monitor.Worker;
using PerformanceStatistics;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<MetricWorker>();
builder.Services.AddHostedService<EventWorker>();

var host = builder.Build();

host.Run();




// tmp start /////////////////////////////////////////

//IPerformanceStatistics stats = PerformanceStatisticsFactory.Create();

//Console.WriteLine($"Platform: {PerformanceStatisticsFactory.CurrentPlatform}");
//Console.WriteLine($"CPU: {stats.System.CpuUtilizationPercent ?? 0}%");
//Console.WriteLine($"Free RAM: {stats.System.MemoryFreeMegabytes ?? 0} MB");

//// Add processes to monitor
//stats.MonitoredProcessNames.Add("dotnet");

//foreach (var kvp in stats.MonitoredProcesses)
//{
//    foreach (var proc in kvp.Value)
//    {
//        Console.WriteLine($"{proc.ProcessName} (PID {proc.ProcessId}): {proc.WorkingSetMemory / 1024 / 1024} MB");
//    }
//}



// tmp end /////////////////////////////////////////
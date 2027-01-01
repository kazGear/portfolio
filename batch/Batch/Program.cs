using Batch.Job;
using Microsoft.Extensions.Configuration;

switch (args)
{
    case ["auto-battle"]:
        await AutoBattleJob.RunAsync(BuildConfiguration());
        return 0;
    case ["--help"] or ["-h"]:
        Console.WriteLine("使用方法: dotnet Batch.dll auto-battle");
        return 0;
    default:
        Console.Error.WriteLine("ジョブ名を指定してください。詳しくは --help。");
        return 1;
}

static IConfiguration BuildConfiguration()
{
    var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
        ?? "Development";

    return new ConfigurationBuilder()
        .SetBasePath(AppContext.BaseDirectory)
        .AddJsonFile("appsettings.json", optional: true)
        .AddJsonFile($"appsettings.{environment}.json", optional: true)
        .AddEnvironmentVariables()
        .Build();
}

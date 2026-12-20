using Microsoft.Extensions.Configuration;

namespace CopilotUsageTracker;

static class Program
{
    [STAThread]
    static async Task Main() {
        ApplicationConfiguration.Initialize();

        var config = new ConfigurationBuilder()
            .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\..\\CopilotUsageTracker.jsonc"))
            .AddEnvironmentVariables()
            .Build();

        var queryURL = config["Github:CopilotQueryEndpoint"];
        var refreshInterval = config["Github:RefreshIntervalSeconds"];
        var app = new App(queryURL!, int.Parse(refreshInterval!));

        Application.Run();
    }
}
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Diagnostics;
using System.Text.Json;

namespace CopilotUsageTracker;

static class Program
{
    [STAThread]
    static async Task Main() {
        ApplicationConfiguration.Initialize();

        if (CheckInstallationAndRelaunch()) {
            return;
        }

        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "CopilotUsageTracker"
        );
        Directory.CreateDirectory(appDataPath);

        var configPath = Path.Combine(appDataPath, "config.jsonc");
        if (!File.Exists(configPath)) {
            WriteDefaultConfig(configPath);
        }

        var config = new ConfigurationBuilder()
            .AddJsonFile(configPath)
            .AddEnvironmentVariables()
            .Build();

        var queryURL = config["Github:CopilotQueryEndpoint"];
        var refreshInterval = config["Github:RefreshIntervalSeconds"];
        var creditsLimit = config["Limits:TotalCredits"];

        var parsedConfig = new Configuration(
            appDataPath,
            queryURL!,
            int.Parse(refreshInterval!),
            int.Parse(creditsLimit!)
        );
        var app = new App(parsedConfig);

        Application.Run();

        app.Dispose();
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    static bool CheckInstallationAndRelaunch() {
        var installPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "CopilotUsageTracker"
        );
        var installedProgram = Path.Combine(installPath, Path.GetFileName(Environment.ProcessPath)!);
        var sourcePath = Path.GetDirectoryName(Environment.ProcessPath)!;

        if (installPath == sourcePath) {
            // Already running out of the install directory
            return false;
        }

        if (File.Exists(installedProgram)) {
            // Already installed.
            // TODO: Check upgrade?
            RelaunchAs(installedProgram);
            return true;
        }

        // Not installed.  Ask if it's wanted.
        var result = MessageBox.Show(
            "Would you like to install CopilotUsageTracker?",
            "Installation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (result == DialogResult.No) {
            // Not wanted.  Just run from current location.
            return false;
        }

        // Copy files to the install directory
        Directory.CreateDirectory(installPath);
        foreach (var filename in Directory.EnumerateFiles(sourcePath)) {
            var shouldCopy = Path.GetExtension(filename) switch {
                ".dll" => true,
                ".exe" => true,
                ".json" => true,
                _ => false
            };
            if (!shouldCopy) {
                continue;
            }

            var relativeFilename = Path.GetRelativePath(sourcePath, filename);
            var installFilename = Path.Combine(installPath, relativeFilename);
            File.Copy(filename, installFilename);
        }

        RelaunchAs(installedProgram);
        return true;
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    static void RelaunchAs(string installedFilename) {
        var processInfo = new ProcessStartInfo(installedFilename) {
            UseShellExecute = true
        };
        Process.Start(processInfo);
    }

    //-------------------------------------------------------------------------------------------------------------------------------------

    static void WriteDefaultConfig(string configPath) {
        var defaultConfig = new {
            Github = new {
                CopilotQueryEndpoint = "https://api.github.com/copilot_internal/user",
                RefreshIntervalSeconds = 60
            },
            Limits = new {
                TotalCredits = 3000
            }
        };

        var configJson = JsonSerializer.Serialize(
            defaultConfig,
            new JsonSerializerOptions(JsonSerializerDefaults.Strict) {
                IndentSize = 4,
                WriteIndented = true
            }
        );

        File.WriteAllText(configPath, configJson);
    }
}
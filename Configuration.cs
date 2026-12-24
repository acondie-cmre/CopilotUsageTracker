namespace CopilotUsageTracker;

record Configuration(
    string AppDataFolder,
    string CopilotQueryEndpoint,
    int RefreshInterval,
    int CreditsLimit
);

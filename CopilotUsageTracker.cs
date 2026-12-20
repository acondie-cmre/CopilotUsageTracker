namespace CopilotUsageTracker;

class CopilotUsageTracker
{
    public struct QuotaSnapshot {
        public long CreditsUsed;
        public float PercentRemaining;
    };

    public struct Snapshot {
        public DateTime When;
        public QuotaSnapshot Chat;
        public QuotaSnapshot Completions;
        public QuotaSnapshot Premium;
        public long TotalCreditsUsed;
    };

    //-------------------------------------------------------------------------------------------------------------------------------------

    private List<Snapshot> _history = [];

    public Snapshot? Latest => _history.Count == 0 ? null : _history[^1];

    //-------------------------------------------------------------------------------------------------------------------------------------

    public void Update(CopilotUsage usage) {
        var snapshot = new Snapshot {
            When = usage.QuotaSnapshots.Chat.TimestampUtc,
            Chat = new QuotaSnapshot {
                CreditsUsed = usage.QuotaSnapshots.Chat.CreditsUsed,
                PercentRemaining = usage.QuotaSnapshots.Chat.PercentRemaining
            },
            Completions = new QuotaSnapshot {
                CreditsUsed = usage.QuotaSnapshots.Completions.CreditsUsed,
                PercentRemaining = usage.QuotaSnapshots.Completions.PercentRemaining
            },
            Premium = new QuotaSnapshot {
                CreditsUsed = usage.QuotaSnapshots.PremiumInteractions.CreditsUsed,
                PercentRemaining = usage.QuotaSnapshots.PremiumInteractions.PercentRemaining
            }
        };
        snapshot.TotalCreditsUsed =
            snapshot.Chat.CreditsUsed +
            snapshot.Completions.CreditsUsed +
            snapshot.Premium.CreditsUsed;

        _history.Add(snapshot);
    }
}

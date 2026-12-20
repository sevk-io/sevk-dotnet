using System.Text.Json;

namespace Sevk.Types;

public sealed class ListActivityParams : SearchableParams
{
    public ActivityType? EventType { get; set; }
    public IReadOnlyList<ActivityAction>? Action { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }
}

public sealed class ListContactActivityParams : PaginatedParams
{
    public string? From { get; set; }
    public string? To { get; set; }
}

public class ActivityItem
{
    public string Id { get; set; } = "";
    public ActivityType EventType { get; set; }
    public ActivityAction Action { get; set; }
    public string? Description { get; set; }
    public ActivityContactRef? Contact { get; set; }
    public ActivityEmailRef? Email { get; set; }
    public ActivityBroadcastRef? Broadcast { get; set; }
    public string? Link { get; set; }
    public string? UserAgent { get; set; }
    public Dictionary<string, JsonElement>? Metadata { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class ActivityContactRef
{
    public string Id { get; set; } = "";
    public string? Email { get; set; }
}

public class ActivityBroadcastRef
{
    public string Id { get; set; } = "";
    public string? Name { get; set; }
}

public class ActivityEmailRef
{
    public string Id { get; set; } = "";
    public string? Subject { get; set; }
    public string? To { get; set; }
}

public class ActivityRates
{
    public double Open { get; set; }
    public double Click { get; set; }
    public double Bounce { get; set; }
    public double Delivery { get; set; }
}

public class ActivityStats
{
    public int SentCount { get; set; }
    public int DeliveredCount { get; set; }
    public int OpenedCount { get; set; }
    public int ClickedCount { get; set; }
    public int BouncedCount { get; set; }
    public int MarketingCount { get; set; }
    public int TransactionalCount { get; set; }
    public ActivityRates Rates { get; set; } = new();
}

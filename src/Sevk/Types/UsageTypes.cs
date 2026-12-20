using System.Text.Json.Serialization;

namespace Sevk.Types;

public class FreeAllowance
{
    [JsonPropertyName("used")]
    public int Used { get; set; }

    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    [JsonPropertyName("remaining")]
    public int Remaining { get; set; }
}

public class InboundUsage : InboundAllowance
{
    [JsonPropertyName("emailsCount")]
    public int EmailsCount { get; set; }

    [JsonPropertyName("resetAt")]
    public DateTimeOffset? ResetAt { get; set; }
}

public class OutboundUsage : OutboundAllowance
{
    [JsonPropertyName("resetAt")]
    public DateTimeOffset? ResetAt { get; set; }
}

public class AutomationUsage
{
    [JsonPropertyName("activeWorkflowCount")]
    public int ActiveWorkflowCount { get; set; }

    [JsonPropertyName("activeWorkflowLimit")]
    public int? ActiveWorkflowLimit { get; set; }

    [JsonPropertyName("workflowStepLimit")]
    public int WorkflowStepLimit { get; set; }

    [JsonPropertyName("monthlyEmailLimit")]
    public int? MonthlyEmailLimit { get; set; }

    [JsonPropertyName("monthlyEmailsUsed")]
    public int MonthlyEmailsUsed { get; set; }

    [JsonPropertyName("freeRuns")]
    public FreeAllowance FreeRuns { get; set; } = new();

    [JsonPropertyName("paidRunsUsed")]
    public int PaidRunsUsed { get; set; }

    [JsonPropertyName("dailyEventLimit")]
    public int? DailyEventLimit { get; set; }

    [JsonPropertyName("dailyEventsUsed")]
    public int? DailyEventsUsed { get; set; }

    [JsonPropertyName("contactDailyEmailLimit")]
    public int? ContactDailyEmailLimit { get; set; }
}

public class ProjectUsage
{
    public string ProjectId { get; set; } = "";
    public string ProjectName { get; set; } = "";

    public int? AudienceLimit { get; set; }
    public int? ContactLimit { get; set; }
    public int? BroadcastLimit { get; set; }
    public int? DomainLimit { get; set; }
    public int? WebhookLimit { get; set; }
    public string? StorageLimit { get; set; }
    public string StorageUsed { get; set; } = "0";
    public int AudiencesCount { get; set; }
    public int ContactsCount { get; set; }
    public int BroadcastsCount { get; set; }

    [JsonPropertyName("monthlyBroadcastsUsed")]
    public int MonthlyBroadcastsUsed { get; set; }

    public int DomainsCount { get; set; }
    public int WebhooksCount { get; set; }

    [JsonPropertyName("inboundEmailsCount")]
    public int InboundEmailsCount { get; set; }

    [JsonPropertyName("inbound")]
    public InboundUsage Inbound { get; set; } = new();

    [JsonPropertyName("outbound")]
    public OutboundUsage Outbound { get; set; } = new();

    [JsonPropertyName("automation")]
    public AutomationUsage Automation { get; set; } = new();
}

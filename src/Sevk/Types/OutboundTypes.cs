using System.Text.Json.Serialization;

namespace Sevk.Types;

public abstract class OutboundAllowance
{
    [JsonPropertyName("monthlyEmailLimit")]
    public int? MonthlyEmailLimit { get; set; }

    [JsonPropertyName("adminMonthlyEmailLimit")]
    public int? AdminMonthlyEmailLimit { get; set; }

    [JsonPropertyName("effectiveMonthlyEmailLimit")]
    public int? EffectiveMonthlyEmailLimit { get; set; }

    [JsonPropertyName("monthlyEmailsUsed")]
    public int MonthlyEmailsUsed { get; set; }

    [JsonPropertyName("limitEmailsUsed")]
    public int LimitEmailsUsed { get; set; }

    [JsonPropertyName("monthlyRemaining")]
    public int? MonthlyRemaining { get; set; }

    [JsonPropertyName("rateLimit")]
    public int? RateLimit { get; set; }

    [JsonPropertyName("freeEmails")]
    public FreeAllowance FreeEmails { get; set; } = new();

    [JsonPropertyName("pausedAt")]
    public DateTimeOffset? PausedAt { get; set; }

    [JsonPropertyName("pausedReason")]
    public string? PausedReason { get; set; }
}

public class OutboundQuota : OutboundAllowance
{
    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";

    [JsonPropertyName("emailPrice")]
    public string EmailPrice { get; set; } = "";

    [JsonPropertyName("resetAt")]
    public DateTimeOffset ResetAt { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
}

public class UpdateOutboundQuotaRequest
{
    public UpdateOutboundQuotaRequest(int? monthlyEmailLimit)
    {
        MonthlyEmailLimit = monthlyEmailLimit;
    }

    [JsonPropertyName("monthlyEmailLimit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int? MonthlyEmailLimit { get; set; }
}

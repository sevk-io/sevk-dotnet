using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class InboundAttachment
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = "";

    [JsonPropertyName("contentType")]
    public string ContentType { get; set; } = "";

    [JsonPropertyName("contentId")]
    public string? ContentId { get; set; }

    [JsonPropertyName("size")]
    public long Size { get; set; }
}

public class InboundEmailReplyToBroadcast
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("subject")]
    public string Subject { get; set; } = "";

    [JsonPropertyName("status")]
    public BroadcastLifecycleStatus Status { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}

public class InboundReplyEmailSummary
{
    public string Id { get; set; } = "";
    public string? Subject { get; set; }
    public string? To { get; set; }
}

public class InboundReplyBroadcastSummary
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

public abstract class InboundEmailBase
{
    public string Id { get; set; } = "";
    public string? MessageId { get; set; }
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public string? Subject { get; set; }
    public InboundEmailStatus Status { get; set; }
    public bool IsSpam { get; set; }
    public bool IsVirus { get; set; }
    public double? SpamScore { get; set; }
    public long RawSize { get; set; }
    public string? DomainId { get; set; }
    public string? ReplyToEmailId { get; set; }
    public string? ReplyToBroadcastId { get; set; }
    public DateTimeOffset ReceivedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class InboundEmailSummary : InboundEmailBase
{
    public InboundReplyEmailSummary? ReplyToEmail { get; set; }
    public InboundReplyBroadcastSummary? ReplyToBroadcast { get; set; }
}

public class InboundEmail : InboundEmailBase
{
    [JsonPropertyName("cc")]
    public List<string> Cc { get; set; } = new();

    [JsonPropertyName("inReplyTo")]
    public string? InReplyTo { get; set; }

    [JsonPropertyName("references")]
    public List<string> References { get; set; } = new();

    [JsonPropertyName("text")]
    public string? Text { get; set; }

    [JsonPropertyName("html")]
    public string? Html { get; set; }

    [JsonPropertyName("headers")]
    public JsonElement? Headers { get; set; }

    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";

    [JsonPropertyName("processedAt")]
    public DateTimeOffset? ProcessedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }

    [JsonPropertyName("attachments")]
    public List<InboundAttachment> Attachments { get; set; } = new();

    [JsonPropertyName("replyToEmail")]
    public EmailReference? ReplyToEmail { get; set; }

    [JsonPropertyName("replyToBroadcast")]
    public InboundEmailReplyToBroadcast? ReplyToBroadcast { get; set; }
}

public class InboundStats
{
    [JsonPropertyName("totalCount")]
    public int TotalCount { get; set; }

    [JsonPropertyName("countsByStatus")]
    [JsonRequired]
    public InboundStatsCounts CountsByStatus { get; set; } = new();

    [JsonPropertyName("spamCount")]
    [JsonRequired]
    public int SpamCount { get; set; }

    [JsonPropertyName("blocklistRejectedCount")]
    [JsonRequired]
    public int BlocklistRejectedCount { get; set; }
}

public class InboundStatsCounts
{
    [JsonPropertyName("RECEIVED")]
    [JsonRequired]
    public int Received { get; set; }
    [JsonPropertyName("PROCESSED")]
    [JsonRequired]
    public int Processed { get; set; }
    [JsonPropertyName("BOUNCED")]
    [JsonRequired]
    public int Bounced { get; set; }
    [JsonPropertyName("BLOCKED")]
    [JsonRequired]
    public int Blocked { get; set; }
    [JsonPropertyName("FAILED")]
    [JsonRequired]
    public int Failed { get; set; }
}

public class InboundRoute
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("pattern")]
    public string Pattern { get; set; } = "";

    [JsonPropertyName("target")]
    public string Target { get; set; } = "";

    [JsonPropertyName("priority")]
    public int Priority { get; set; }

    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
}

public class InboundBlocklistEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = "";

    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";

    [JsonPropertyName("type")]
    public InboundBlocklistType Type { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; } = "";

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
}

public abstract class InboundAllowance
{
    [JsonPropertyName("monthlyEmailLimit")]
    public int? MonthlyEmailLimit { get; set; }

    [JsonPropertyName("monthlyEmailsUsed")]
    public int MonthlyEmailsUsed { get; set; }

    [JsonPropertyName("monthlyRemaining")]
    public int? MonthlyRemaining { get; set; }

    [JsonPropertyName("freeEmails")]
    public FreeAllowance FreeEmails { get; set; } = new();

    [JsonPropertyName("pausedAt")]
    public DateTimeOffset? PausedAt { get; set; }

    [JsonPropertyName("pausedReason")]
    public string? PausedReason { get; set; }
}

public class InboundQuota : InboundAllowance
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

public class InboundSecurityConfig
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [JsonPropertyName("domainId")]
    public string DomainId { get; set; } = "";

    [JsonPropertyName("dmarcStrict")]
    public bool DmarcStrict { get; set; }

    [JsonPropertyName("spfRequired")]
    public bool SpfRequired { get; set; }

    [JsonPropertyName("spamThreshold")]
    [JsonRequired]
    public double? SpamThreshold { get; set; }

    [JsonPropertyName("catchAllEnabled")]
    public bool CatchAllEnabled { get; set; }

    [JsonPropertyName("acceptedRecipients")]
    public List<string> AcceptedRecipients { get; set; } = new();

    [JsonPropertyName("maxAttachmentSize")]
    public long MaxAttachmentSize { get; set; }

    [JsonPropertyName("allowedMimeTypes")]
    public List<string> AllowedMimeTypes { get; set; } = new();

    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("platform")]
    [JsonRequired]
    public InboundSecurityPlatform Platform { get; set; } = new();
}

public class InboundSecurityPlatform
{
    [JsonPropertyName("maxAttachmentSizeCap")]
    public long MaxAttachmentSizeCap { get; set; }
}

public class InboundListResponse : ListResponse<InboundEmailSummary>
{
}

public class InboundAttachmentDownload
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = "";

    [JsonPropertyName("filename")]
    public string Filename { get; set; } = "";

    [JsonPropertyName("contentType")]
    public string ContentType { get; set; } = "";
}

public sealed class ListInboundParams : SearchableParams
{
    public InboundEmailStatus? Status { get; set; }
    public string? DomainId { get; set; }
    public string? BroadcastId { get; set; }
    public bool? IsSpam { get; set; }
    public bool? IsVirus { get; set; }
}

public sealed class InboundStatsParams
{
    public string? DomainId { get; set; }
}

public class CreateInboundRouteRequest
{
    public CreateInboundRouteRequest()
    {
    }

    public CreateInboundRouteRequest(string name, string pattern, string target)
    {
        Name = name;
        Pattern = pattern;
        Target = target;
    }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("pattern")]
    public string Pattern { get; set; } = "";

    [JsonPropertyName("target")]
    public string Target { get; set; } = "";

    [JsonPropertyName("priority")]
    public int? Priority { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }
}

public class UpdateInboundRouteRequest
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("pattern")]
    public string? Pattern { get; set; }

    [JsonPropertyName("target")]
    public string? Target { get; set; }

    [JsonPropertyName("priority")]
    public int? Priority { get; set; }

    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }
}

public class AddInboundBlocklistRequest
{
    public AddInboundBlocklistRequest()
    {
    }

    public AddInboundBlocklistRequest(InboundBlocklistType type, string value)
    {
        Type = type;
        Value = value;
    }

    [JsonPropertyName("type")]
    public InboundBlocklistType Type { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; } = "";

    [JsonPropertyName("reason")]
    public string? Reason { get; set; }
}

public class UpdateInboundQuotaRequest
{
    public UpdateInboundQuotaRequest(int? monthlyEmailLimit)
    {
        MonthlyEmailLimit = monthlyEmailLimit;
    }

    [JsonPropertyName("monthlyEmailLimit")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int? MonthlyEmailLimit { get; set; }
}

public class UpdateInboundSecurityRequest
{
    [JsonPropertyName("dmarcStrict")]
    public bool? DmarcStrict { get; set; }

    [JsonPropertyName("spfRequired")]
    public bool? SpfRequired { get; set; }

    [JsonPropertyName("spamThreshold")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<double?> SpamThreshold { get; set; }

    [JsonPropertyName("catchAllEnabled")]
    public bool? CatchAllEnabled { get; set; }

    [JsonPropertyName("acceptedRecipients")]
    public List<string>? AcceptedRecipients { get; set; }

    [JsonPropertyName("maxAttachmentSize")]
    public long? MaxAttachmentSize { get; set; }

    [JsonPropertyName("allowedMimeTypes")]
    public List<string>? AllowedMimeTypes { get; set; }
}

public class InboundRoutesListResponse : ListResponse<InboundRoute>
{
}

public class InboundBlocklistListResponse : ListResponse<InboundBlocklistEntry>
{
}

using System.Text.Json.Serialization;

namespace Sevk.Types;

public class BroadcastBase
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Subject { get; set; } = "";
    public string Body { get; set; } = "";
    public ContentStyle Style { get; set; } = ContentStyle.Markup;
    public BroadcastLifecycleStatus Status { get; set; } = BroadcastLifecycleStatus.Draft;
    public BroadcastTargetType TargetType { get; set; } = BroadcastTargetType.All;
    public string? AudienceId { get; set; }
    public string? TopicId { get; set; }
    public string? SegmentId { get; set; }
    public string? Email { get; set; }
    public string? SenderName { get; set; }
    public string? ReplyTo { get; set; }
    public bool ReplyToInbound { get; set; }
    public string? DomainId { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public string ProjectId { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    [JsonPropertyName("deliveredAt")]
    public DateTimeOffset? DeliveredAt { get; set; }

    [JsonPropertyName("includeListUnsubscribeHeader")]
    public bool IncludeListUnsubscribeHeader { get; set; }

    [JsonPropertyName("openTracking")]
    public bool? OpenTracking { get; set; }

    [JsonPropertyName("clickTracking")]
    public bool? ClickTracking { get; set; }

    [JsonPropertyName("audience")]
    public BroadcastAudienceRef? Audience { get; set; }

    [JsonPropertyName("topic")]
    public BroadcastTopicRef? Topic { get; set; }

    [JsonPropertyName("segment")]
    public BroadcastSegmentRef? Segment { get; set; }

    [JsonPropertyName("domain")]
    public BroadcastDomainRef? Domain { get; set; }
}

public class BroadcastSummary : BroadcastBase
{
    public string? EstimatedCost { get; set; }
    public string? ActualCost { get; set; }
    public int RecipientCount { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public int DeliveredCount { get; set; }
    public int OpenedCount { get; set; }
    public int ClickedCount { get; set; }
    public int BouncedCount { get; set; }
    public int ComplainedCount { get; set; }
    public int UnsubscribedCount { get; set; }
}

public class BroadcastWithVariants : BroadcastBase
{
    public List<BroadcastVariant> Variants { get; set; } = new();
    public BroadcastAbTest? AbTest { get; set; }
}

public class Broadcast : BroadcastSummary
{
    public List<BroadcastVariant> Variants { get; set; } = new();
    public BroadcastAbTest? AbTest { get; set; }
}

public class BroadcastTopicRef
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public int ContactsCount { get; set; }
    public int SubscribedContactsCount { get; set; }
    public int BroadcastsCount { get; set; }
}

public class BroadcastAudienceRef : BroadcastTopicRef
{
    public int TopicsCount { get; set; }
    public int SegmentsCount { get; set; }
}

public class BroadcastSegmentRef
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

public class BroadcastDomainRef
{
    public string Id { get; set; } = "";
    public string Domain { get; set; } = "";
    public string? SenderName { get; set; }
    public bool Verified { get; set; }
}

public class BroadcastVariant
{
    public string Id { get; set; } = "";
    [JsonPropertyName("broadcastId")]
    public string BroadcastId { get; set; } = "";
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
    public string Label { get; set; } = "";
    public string? Subject { get; set; }
    public string? Body { get; set; }
    [JsonPropertyName("senderName")]
    public string? SenderName { get; set; }
    [JsonPropertyName("recipientCount")]
    public int RecipientCount { get; set; }
    [JsonPropertyName("sentCount")]
    public int SentCount { get; set; }
    [JsonPropertyName("failedCount")]
    public int FailedCount { get; set; }
    [JsonPropertyName("deliveredCount")]
    public int DeliveredCount { get; set; }
    [JsonPropertyName("openedCount")]
    public int OpenedCount { get; set; }
    [JsonPropertyName("clickedCount")]
    public int ClickedCount { get; set; }
    [JsonPropertyName("bouncedCount")]
    public int BouncedCount { get; set; }
    [JsonPropertyName("complainedCount")]
    public int ComplainedCount { get; set; }
    [JsonPropertyName("unsubscribedCount")]
    public int UnsubscribedCount { get; set; }
    [JsonPropertyName("isWinner")]
    public bool IsWinner { get; set; }
}

public class BroadcastAbTest
{
    public string Id { get; set; } = "";
    [JsonPropertyName("broadcastId")]
    public string BroadcastId { get; set; } = "";
    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; }
    [JsonPropertyName("updatedAt")]
    public DateTimeOffset UpdatedAt { get; set; }
    [JsonPropertyName("testPercent")]
    public int TestPercent { get; set; }
    [JsonPropertyName("evalAfterMinutes")]
    public int EvalAfterMinutes { get; set; }
    [JsonPropertyName("winnerMetric")]
    public AbTestMetric WinnerMetric { get; set; }
    public AbTestStatus Status { get; set; }
    [JsonPropertyName("scheduledEvalAt")]
    public DateTimeOffset? ScheduledEvalAt { get; set; }
    [JsonPropertyName("winnerVariantId")]
    public string? WinnerVariantId { get; set; }
    [JsonPropertyName("evaluatedAt")]
    public DateTimeOffset? EvaluatedAt { get; set; }
}

public class ActiveBroadcast
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public BroadcastLifecycleStatus Status { get; set; }
    [JsonPropertyName("sentCount")]
    public int SentCount { get; set; }
    [JsonPropertyName("failedCount")]
    public int FailedCount { get; set; }
    [JsonPropertyName("recipientCount")]
    public int RecipientCount { get; set; }
    [JsonPropertyName("scheduledAt")]
    public DateTimeOffset? ScheduledAt { get; set; }
    [JsonPropertyName("abTest")]
    public ActiveBroadcastAbTest? AbTest { get; set; }
}

public class ActiveBroadcastAbTest
{
    public AbTestStatus Status { get; set; }
    [JsonPropertyName("scheduledEvalAt")]
    public DateTimeOffset? ScheduledEvalAt { get; set; }
    [JsonPropertyName("testPercent")]
    public int TestPercent { get; set; }
}

public class VariantInput
{
    public VariantInput()
    {
    }

    public VariantInput(string label)
    {
        Label = label;
    }

    public string Label { get; set; } = "";
    public string? Subject { get; set; }
    public string? Body { get; set; }
    [JsonPropertyName("senderName")]
    public string? SenderName { get; set; }
}

public class AbTestConfigInput
{
    public AbTestConfigInput()
    {
    }

    public AbTestConfigInput(int testPercent, int evalAfterMinutes)
    {
        TestPercent = testPercent;
        EvalAfterMinutes = evalAfterMinutes;
    }

    [JsonPropertyName("testPercent")]
    public int TestPercent { get; set; }
    [JsonPropertyName("evalAfterMinutes")]
    public int EvalAfterMinutes { get; set; }
    [JsonPropertyName("winnerMetric")]
    public AbTestMetric? WinnerMetric { get; set; }
}

public class CreateBroadcastRequest
{
    public CreateBroadcastRequest()
    {
    }

    public CreateBroadcastRequest(string name, string subject, string senderName, string domainId)
    {
        Name = name;
        Subject = subject;
        SenderName = senderName;
        DomainId = domainId;
    }

    public string Name { get; set; } = "";
    public string Subject { get; set; } = "";
    public string? Body { get; set; }
    public ContentStyle? Style { get; set; }
    public BroadcastTargetType? TargetType { get; set; }
    public string? AudienceId { get; set; }
    public string? TopicId { get; set; }
    public string? SegmentId { get; set; }
    public string SenderName { get; set; } = "";
    public string? Email { get; set; }
    public string? ReplyTo { get; set; }
    public bool? ReplyToInbound { get; set; }
    public string DomainId { get; set; } = "";
    public string? ScheduledAt { get; set; }
    public bool? IncludeListUnsubscribeHeader { get; set; }
    public bool? OpenTracking { get; set; }
    public bool? ClickTracking { get; set; }
    public List<VariantInput>? Variants { get; set; }
    [JsonPropertyName("abTest")]
    public AbTestConfigInput? AbTest { get; set; }
}

public class UpdateBroadcastRequest
{
    public string? Name { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public ContentStyle? Style { get; set; }
    public BroadcastTargetType? TargetType { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> AudienceId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> TopicId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> SegmentId { get; set; }
    public string? SenderName { get; set; }
    public string? Email { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> ReplyTo { get; set; }
    public bool? ReplyToInbound { get; set; }
    public string? DomainId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> ScheduledAt { get; set; }
    public bool? IncludeListUnsubscribeHeader { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<bool?> OpenTracking { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<bool?> ClickTracking { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<List<VariantInput>> Variants { get; set; }
    [JsonPropertyName("abTest")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<AbTestConfigInput> AbTest { get; set; }
}

public sealed class ListBroadcastsParams : SearchableParams
{
    public BroadcastLifecycleStatus? Status { get; set; }
}

public class BroadcastStatusWarning
{
    public BroadcastStatusWarningType Type { get; set; }
    public string Message { get; set; } = "";
    public int FailedCount { get; set; }
}

public class BroadcastStatusProgress
{
    public int Percentage { get; set; }
    public int SentCount { get; set; }
    public int RecipientCount { get; set; }
    public int PendingCount { get; set; }
    public long? EstimatedTimeRemainingMs { get; set; }
}

public class BroadcastStatusSchedule
{
    public DateTimeOffset? ScheduledAt { get; set; }
    public long TimeUntilSendMs { get; set; }
    public bool IsPastDue { get; set; }
}

public class BroadcastStatusCompletion
{
    public DateTimeOffset? CompletedAt { get; set; }
    public int SentCount { get; set; }
    public int SuccessRate { get; set; }
}

public class BroadcastStatus
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    [JsonPropertyName("status")]
    public BroadcastLifecycleStatus Status { get; set; }
    public int RecipientCount { get; set; }
    public int SentCount { get; set; }
    public int FailedCount { get; set; }
    public int PendingCount { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? SentAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public string? Step { get; set; }
    public string? StepLabel { get; set; }
    public int? StepIndex { get; set; }
    public int? StepCount { get; set; }
    public double? StepProgress { get; set; }
    public BroadcastStatusWarning? Warning { get; set; }
    public BroadcastStatusProgress? Progress { get; set; }
    public BroadcastStatusSchedule? Schedule { get; set; }
    public BroadcastStatusCompletion? Completion { get; set; }
}

public class BroadcastEmail
{
    public string Id { get; set; } = "";
    public string? MessageId { get; set; }
    public string To { get; set; } = "";
    public string Subject { get; set; } = "";
    public BroadcastEmailStatus Status { get; set; }
    public EmailType Type { get; set; }
    public DateTimeOffset? OpenedAt { get; set; }
    public DateTimeOffset? ClickedAt { get; set; }
    public DateTimeOffset? UnsubscribedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public BroadcastEmailContact Contact { get; set; } = new();
}

public class BroadcastEmailContact
{
    public string? Id { get; set; }
    public string Email { get; set; } = "";
}

public class BroadcastCostEstimate
{
    public string EstimatedCost { get; set; } = "";
    public string EmailPrice { get; set; } = "";
    public int RecipientCount { get; set; }
    public string CurrentBalance { get; set; } = "";
    public bool HasSufficientBalance { get; set; }
    public string Shortfall { get; set; } = "";
    public int AvailableFreeEmailsCount { get; set; }
    public int FreeEmailsCount { get; set; }
    public int PaidEmailsCount { get; set; }
}

public class BroadcastRecipientEstimateRequest
{
    private BroadcastRecipientEstimateRequest(
        BroadcastTargetType targetType, string? audienceId = null, string? topicId = null, string? segmentId = null)
    {
        TargetType = targetType;
        AudienceId = audienceId;
        TopicId = topicId;
        SegmentId = segmentId;
    }

    public BroadcastTargetType TargetType { get; }
    public string? AudienceId { get; }
    public string? TopicId { get; }
    public string? SegmentId { get; }

    /// <summary>Targets every subscribed contact.</summary>
    public static BroadcastRecipientEstimateRequest All(
        string? audienceId = null, string? topicId = null, string? segmentId = null) =>
        new(BroadcastTargetType.All, audienceId, topicId, segmentId);

    /// <summary>Targets an audience.</summary>
    public static BroadcastRecipientEstimateRequest Audience(
        string audienceId, string? topicId = null, string? segmentId = null) =>
        new(BroadcastTargetType.Audience, audienceId, topicId, segmentId);

    /// <summary>Targets a topic.</summary>
    public static BroadcastRecipientEstimateRequest Topic(
        string topicId, string? audienceId = null, string? segmentId = null) =>
        new(BroadcastTargetType.Topic, audienceId, topicId, segmentId);

    /// <summary>Targets a segment.</summary>
    public static BroadcastRecipientEstimateRequest Segment(
        string segmentId, string? audienceId = null, string? topicId = null) =>
        new(BroadcastTargetType.Segment, audienceId, topicId, segmentId);
}

public class SendTestRequest
{
    public SendTestRequest()
    {
    }

    public SendTestRequest(List<string> emails)
    {
        Emails = emails;
    }

    public List<string> Emails { get; set; } = new();
}

public class BroadcastRecipientEstimate
{
    public int RecipientCount { get; set; }
}

public class SendTestResponse
{
    public int TestEmailCount { get; set; }
    public string Message { get; set; } = "";
}

public class BroadcastAnalytics
{
    public int AttemptedCount { get; set; }
    public int SentCount { get; set; }
    public int DeliveredCount { get; set; }
    public int OpenedCount { get; set; }
    public int ClickedCount { get; set; }
    public int ClickCount { get; set; }
    public int BouncedCount { get; set; }
    public int FailedCount { get; set; }
    public int UnsubscribedCount { get; set; }
    public BroadcastAnalyticsRates Rates { get; set; } = new();
}

public class BroadcastAnalyticsRates
{
    public double Delivery { get; set; }
    public double Open { get; set; }
    public double Click { get; set; }
    public double Bounce { get; set; }
    public double Unsubscribe { get; set; }
}

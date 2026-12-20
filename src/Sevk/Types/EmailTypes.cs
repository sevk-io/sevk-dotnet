using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class EmailAttachment
{
    public EmailAttachment()
    {
    }

    public EmailAttachment(string filename, string content, string contentType)
    {
        Filename = filename;
        Content = content;
        ContentType = contentType;
    }

    public string Filename { get; set; } = "";
    public string Content { get; set; } = "";
    public string ContentType { get; set; } = "";
    public string? ContentId { get; set; }
}

public class EmailReference
{
    public string Id { get; set; } = "";
    public string? MessageId { get; set; }
    public string? Subject { get; set; }
    public string? To { get; set; }
    public string? From { get; set; }
    public EmailStatus Status { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public string? BroadcastId { get; set; }
    public string? ContactId { get; set; }
}

public class Email : EmailReference
{
    public string? ProviderMessageId { get; set; }
    public string? Html { get; set; }
    public string? Text { get; set; }
    public EmailType Type { get; set; }
    public string? UserAgent { get; set; }
    public DateTimeOffset? OpenedAt { get; set; }
    public DateTimeOffset? ClickedAt { get; set; }
    public DateTimeOffset? UnsubscribedAt { get; set; }
    public DateTimeOffset? ScheduledAt { get; set; }
    public DateTimeOffset? CancelledAt { get; set; }
    public string ProjectId { get; set; } = "";
    public string? BroadcastVariantId { get; set; }
    public string? WorkflowId { get; set; }
    public string? WorkflowExecutionId { get; set; }
    public string? WorkflowStepKey { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class SendEmailResponse
{
    public List<string> Ids { get; set; } = new();
}

public abstract class EmailContent
{
    protected EmailContent()
    {
    }

    protected EmailContent(string from, string subject)
    {
        From = from;
        Subject = subject;
    }

    [JsonPropertyOrder(-3)]
    public string From { get; set; } = "";

    [JsonPropertyOrder(-1)]
    public string Subject { get; set; } = "";

    public string? Html { get; set; }
    public string? Text { get; set; }

    [JsonIgnore]
    public string? Markup { get; set; }

    public StringOrList? ReplyTo { get; set; }
    public StringOrList? Cc { get; set; }
    public StringOrList? Bcc { get; set; }
    public List<EmailAttachment>? Attachments { get; set; }
    public bool? OpenTracking { get; set; }
    public bool? ClickTracking { get; set; }
    public Dictionary<string, string>? Headers { get; set; }
}

public class SendEmailRequest : EmailContent
{
    public SendEmailRequest()
    {
    }

    public SendEmailRequest(string from, StringOrList to, string subject) : base(from, subject)
    {
        To = to;
    }

    [JsonPropertyOrder(-2)]
    public StringOrList To { get; set; } = "";

    [JsonPropertyOrder(1)]
    public string? ScheduledAt { get; set; }
}

public class UpdateScheduledEmailRequest
{
    public UpdateScheduledEmailRequest()
    {
    }

    public UpdateScheduledEmailRequest(string scheduledAt)
    {
        ScheduledAt = scheduledAt;
    }

    public string ScheduledAt { get; set; } = "";
}

public class SendEmailBatchRequest
{
    public SendEmailBatchRequest()
    {
    }

    public SendEmailBatchRequest(List<SendEmailBatchItem> emails)
    {
        Emails = emails;
    }

    public List<SendEmailBatchItem> Emails { get; set; } = new();
}

public class SendEmailBatchItem : EmailContent
{
    public SendEmailBatchItem()
    {
    }

    public SendEmailBatchItem(string from, string to, string subject) : base(from, subject)
    {
        To = to;
    }

    [JsonPropertyOrder(-2)]
    public string To { get; set; } = "";
}

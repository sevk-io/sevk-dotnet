using System.Text.Json.Serialization;

namespace Sevk.Types;

public class CreateWebhookRequest
{
    public CreateWebhookRequest()
    {
    }

    public CreateWebhookRequest(string url, List<WebhookEventType> events)
    {
        Url = url;
        Events = events;
    }

    public string Url { get; set; } = "";
    public List<WebhookEventType> Events { get; set; } = new();
    public bool? Enabled { get; set; }
}

public class UpdateWebhookRequest
{
    public string? Url { get; set; }
    public List<WebhookEventType>? Events { get; set; }
    public bool? Enabled { get; set; }
}

public class WebhookEventsResponse
{
    public List<WebhookEvent> Items { get; set; } = new();
}

public class Webhook
{
    public string Id { get; set; } = "";
    public string Url { get; set; } = "";
    public List<WebhookEventType> Events { get; set; } = new();
    public bool Enabled { get; set; }
    public bool HasSecret { get; set; }
    public int FailureCount { get; set; }
    public DateTimeOffset? LastFailureAt { get; set; }
    public DateTimeOffset? LastDeliveryAt { get; set; }
    public DateTimeOffset? DisabledAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }

    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";
}

public class CreatedWebhook : Webhook
{
    [JsonRequired]
    public string Secret { get; set; } = "";
}

public class WebhookListResponse : ListResponse<Webhook>
{
}

public class WebhookTestResponse
{
    public bool Success { get; set; }
    public int Status { get; set; }
    public string StatusText { get; set; } = "";
    public string Message { get; set; } = "";
}

public class RotateWebhookResponse
{
    public string Id { get; set; } = "";
    [JsonRequired]
    public string Secret { get; set; } = "";
}

public class WebhookEvent
{
    public WebhookEventType Name { get; set; }
    public WebhookEventCategory Category { get; set; }
    public string Description { get; set; } = "";
}

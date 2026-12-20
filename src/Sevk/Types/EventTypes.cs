using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class SendEventRequest
{
    public SendEventRequest(string name, EventIdentity identity)
    {
        Name = name;
        ContactId = identity.ContactId;
        Email = identity.Email;
        ExternalId = identity.ExternalId;
    }

    public string Name { get; set; }
    public string? ContactId { get; }
    public string? Email { get; }
    public string? ExternalId { get; }
    public Dictionary<string, object?>? Data { get; set; }
    public Dictionary<string, object?>? ContactData { get; set; }
    public string? OccurredAt { get; set; }
    public bool? Backfill { get; set; }
}

public class SendEventResponse
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string ContactId { get; set; } = "";
    public DateTimeOffset OccurredAt { get; set; }
}

public class SendEventBatchRequest
{
    public SendEventBatchRequest(List<SendEventRequest> events)
    {
        Events = events;
    }

    public List<SendEventRequest> Events { get; set; }
}

public class EventOutcome
{
    public string WorkflowId { get; set; } = "";
    public string? WorkflowName { get; set; }
    public string? ExecutionId { get; set; }
    public string Outcome { get; set; } = "";
}

public class SimulateEventResponse
{
    public List<EventOutcome> Outcomes { get; set; } = new();
}

public class ContactEvent
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string ContactId { get; set; } = "";
    public string? ContactEmail { get; set; }
    public Dictionary<string, JsonElement> Data { get; set; } = new();
    public EventSource Source { get; set; }
    public bool Backfill { get; set; }
    public int Depth { get; set; }
    public List<EventOutcome>? Outcomes { get; set; }
    public DateTimeOffset OccurredAt { get; set; }
    public DateTimeOffset? DispatchedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public sealed class ListContactEventsParams : EventFilterParams
{
}

public sealed class ListEventsParams : EventFilterParams
{
    public string? ContactId { get; set; }
}

public class EventDefinition
{
    public string Name { get; set; } = "";
    public Dictionary<string, EventDataType>? Schema { get; set; }
    public List<string> DataKeys { get; set; } = new();
    public DateTimeOffset? LastSeenAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class EventDefinitionListResponse : ListResponse<EventDefinition>
{
}

public class CreateEventDefinitionRequest
{
    public CreateEventDefinitionRequest(string name)
    {
        Name = name;
    }

    public string Name { get; set; }
    public Dictionary<string, EventDataType>? Schema { get; set; }
}

public class UpdateEventDefinitionRequest
{
    public UpdateEventDefinitionRequest(Dictionary<string, EventDataType>? schema)
    {
        Schema = schema;
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public Dictionary<string, EventDataType>? Schema { get; set; }
}

public class DeleteEventDefinitionResponse
{
    public string Name { get; set; } = "";
    public bool Deleted { get; set; }
}

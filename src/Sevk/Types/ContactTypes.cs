using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class Contact : ContactSummary
{
    public Dictionary<string, JsonElement>? Data { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public string ProjectId { get; set; } = "";
    public DateTimeOffset? LastEventAt { get; set; }

    [JsonPropertyName("unsubscribedAt")]
    public DateTimeOffset? UnsubscribedAt { get; set; }

    [JsonPropertyName("unsubscribedBy")]
    public ContactUnsubscribeActor? UnsubscribedBy { get; set; }

    [JsonPropertyName("resubscriptionLocked")]
    public bool ResubscriptionLocked { get; set; }

    [JsonPropertyName("bounceCount")]
    public int BounceCount { get; set; }

    [JsonPropertyName("lastBouncedAt")]
    public DateTimeOffset? LastBouncedAt { get; set; }
}

public class CreateContactRequest
{
    public CreateContactRequest()
    {
    }

    public CreateContactRequest(string email)
    {
        Email = email;
    }

    public string Email { get; set; } = "";
    public bool? Subscribed { get; set; }
    public Dictionary<string, object?>? Data { get; set; }
    public string? ExternalId { get; set; }
}

public abstract class ContactUpdateFields
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> ExternalId { get; set; }
    public bool? Subscribed { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<Dictionary<string, object?>> Data { get; set; }
}

public class UpdateContactRequest : ContactUpdateFields
{
    [JsonPropertyOrder(-1)]
    public string? Email { get; set; }
}

public class ContactSummary
{
    public string Id { get; set; } = "";
    public string Email { get; set; } = "";
    public string? ExternalId { get; set; }
    public bool Subscribed { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class AddContactsRequest
{
    public AddContactsRequest(List<string> contactIds)
    {
        ContactIds = contactIds;
    }

    public List<string> ContactIds { get; set; }
}

public class AddContactsResponse
{
    public int AddedCount { get; set; }
    public List<ContactSummary> Contacts { get; set; } = new();
}

public class UpdateContactBatchEntry : ContactUpdateFields
{
    public UpdateContactBatchEntry()
    {
    }

    public UpdateContactBatchEntry(string email)
    {
        Email = email;
    }

    [JsonPropertyOrder(-1)]
    public string Email { get; set; } = "";
}

public class UpdateContactBatchRequest
{
    public UpdateContactBatchRequest()
    {
    }

    public UpdateContactBatchRequest(List<UpdateContactBatchEntry> contacts)
    {
        Contacts = contacts;
    }

    public List<UpdateContactBatchEntry> Contacts { get; set; } = new();
    public bool? TriggerWorkflows { get; set; }
}

public class ContactBatchResult
{
    public string? Id { get; set; }
    public string? Email { get; set; }
    public string? ExternalId { get; set; }
    public bool? Subscribed { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public BatchItemError? Error { get; set; }
}

public class ContactBatchResponse
{
    public List<ContactBatchResult> Results { get; set; } = new();
    public int SuccessCount { get; set; }
    public int FailedCount { get; set; }
}

public class CreateContactBatchRequest
{
    public CreateContactBatchRequest()
    {
    }

    public CreateContactBatchRequest(List<CreateContactRequest> contacts)
    {
        Contacts = contacts;
    }

    public List<CreateContactRequest> Contacts { get; set; } = new();
    public string? AudienceId { get; set; }
    public string? TopicId { get; set; }
    public bool? TriggerWorkflows { get; set; }
}

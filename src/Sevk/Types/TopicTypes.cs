using System.Text.Json.Serialization;

namespace Sevk.Types;

public class TopicMutationResponse
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public string AudienceId { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class Topic : TopicMutationResponse
{
    public int ContactsCount { get; set; }
    public int SubscribedContactsCount { get; set; }
    public int BroadcastsCount { get; set; }
}

public class CreateTopicRequest
{
    public CreateTopicRequest()
    {
    }

    public CreateTopicRequest(string audienceId, string name)
    {
        AudienceId = audienceId;
        Name = name;
    }

    public string AudienceId { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
}

public class UpdateTopicRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
}

public sealed class ListTopicContactsParams : SearchableParams
{
    public bool? Subscribed { get; set; }
}

public class RemoveTopicContactResponse
{
    [JsonPropertyName("topicId")]
    public string TopicId { get; set; } = "";
    [JsonPropertyName("contactId")]
    public string ContactId { get; set; } = "";
    [JsonPropertyName("removed")]
    public bool Removed { get; set; }
}

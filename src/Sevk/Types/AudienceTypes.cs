using System.Text.Json.Serialization;

namespace Sevk.Types;

public class AudienceMutationResponse
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public AudienceVisibility Visibility { get; set; } = AudienceVisibility.Public;
    public string ProjectId { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class Audience : AudienceMutationResponse
{
    public int ContactsCount { get; set; }
    public int SubscribedContactsCount { get; set; }
    public int BroadcastsCount { get; set; }
    public int TopicsCount { get; set; }
    public int SegmentsCount { get; set; }
}

public class CreateAudienceRequest
{
    public CreateAudienceRequest()
    {
    }

    public CreateAudienceRequest(string name)
    {
        Name = name;
    }

    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public AudienceVisibility? Visibility { get; set; }
}

public class UpdateAudienceRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public AudienceVisibility? Visibility { get; set; }
}

public class RemoveAudienceContactResponse
{
    [JsonPropertyName("audienceId")]
    public string AudienceId { get; set; } = "";
    [JsonPropertyName("contactId")]
    public string ContactId { get; set; } = "";
    [JsonPropertyName("removed")]
    public bool Removed { get; set; }
}

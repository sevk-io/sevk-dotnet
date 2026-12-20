namespace Sevk.Types;

public class SubscribeResponseAudience
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

public class SubscribeResponse
{
    public bool Changed { get; set; }
    public ContactSummary Contact { get; set; } = new();
    public SubscribeResponseAudience? Audience { get; set; }
}

public class UnsubscribeResponse
{
    public bool Changed { get; set; }
    public ContactSummary Contact { get; set; } = new();
}

public class SubscribeRequest
{
    public SubscribeRequest()
    {
    }

    public SubscribeRequest(string email)
    {
        Email = email;
    }

    public string Email { get; set; } = "";
    public string? AudienceId { get; set; }
    public Dictionary<string, object?>? Data { get; set; }
}

public class UnsubscribeRequest
{
    public string? Email { get; set; }
    public string? ContactId { get; set; }
    public string? BroadcastId { get; set; }
}

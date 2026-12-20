namespace Sevk.Types;

public sealed class ListAudienceContactsParams : SearchableParams
{
    public bool? Subscribed { get; set; }
    public string? ExcludeTopicId { get; set; }
}

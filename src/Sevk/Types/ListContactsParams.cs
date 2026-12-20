namespace Sevk.Types;

public sealed class ListContactsParams : SearchableParams
{
    public string? ExternalId { get; set; }
    public string? ExcludeAudienceId { get; set; }
    public bool? Subscribed { get; set; }
}

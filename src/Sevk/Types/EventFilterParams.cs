namespace Sevk.Types;

public abstract class EventFilterParams : PaginatedParams
{
    public string? Name { get; set; }
    public string? From { get; set; }
    public string? To { get; set; }
}

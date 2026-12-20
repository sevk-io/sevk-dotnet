namespace Sevk.Types;

public abstract class SearchableParams : PaginatedParams
{
    public string? Search { get; set; }
}

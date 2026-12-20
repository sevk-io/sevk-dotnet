namespace Sevk.Types;

public abstract class PaginatedParams
{
    public int? Page { get; set; }
    public int? Limit { get; set; }
    public string? After { get; set; }
    public string? Before { get; set; }
}

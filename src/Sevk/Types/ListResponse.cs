using System.Text.Json.Serialization;

namespace Sevk.Types;
public class ListResponse<T>
{
    public List<T> Items { get; set; } = new();
    public int? Total { get; set; }
    public int? Page { get; set; }
    public int? TotalPages { get; set; }
    [JsonPropertyName("hasMore")]
    public bool? HasMore { get; set; }
    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; set; }

    [JsonPropertyName("prevCursor")]
    public string? PrevCursor { get; set; }
}

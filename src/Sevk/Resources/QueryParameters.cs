using System.Text.Json;
using Sevk.Types;

namespace Sevk.Resources;

internal sealed class QueryParameters
{
    private readonly List<string> _values = new();

    public QueryParameters Add(string name, string? value)
    {
        if (value is not null)
            _values.Add($"{name}={Uri.EscapeDataString(value)}");

        return this;
    }

    public QueryParameters Add(string name, int? value)
    {
        if (value.HasValue)
            _values.Add($"{name}={value.Value}");

        return this;
    }

    public QueryParameters Add(string name, bool? value)
    {
        if (value.HasValue)
            _values.Add($"{name}={(value.Value ? "true" : "false")}");

        return this;
    }

    public QueryParameters Add<TEnum>(string name, TEnum? value)
        where TEnum : struct, Enum
    {
        if (value.HasValue)
        {
            var serialized = JsonSerializer.SerializeToElement(value.Value);
            var text = serialized.ValueKind == JsonValueKind.String
                ? serialized.GetString()!
                : serialized.GetRawText();
            _values.Add($"{name}={Uri.EscapeDataString(text)}");
        }

        return this;
    }

    public QueryParameters AddPagination(SearchableParams parameters)
    {
        AddPagination(parameters.Page, parameters.Limit, parameters.After, parameters.Before);
        Add("search", parameters.Search);

        return this;
    }

    public QueryParameters AddPagination(PaginatedParams parameters)
    {
        AddPagination(parameters.Page, parameters.Limit, parameters.After, parameters.Before);
        return this;
    }

    public QueryParameters AddPagination(
        int? page,
        int? limit,
        string? after,
        string? before)
    {
        Add("page", page);
        Add("after", after);
        Add("before", before);
        Add("limit", limit);

        return this;
    }

    public QueryParameters AddAudienceScopedList(AudienceScopedListParams parameters)
    {
        Add("audienceId", parameters.AudienceId);
        AddPagination(parameters);

        return this;
    }

    public QueryParameters AddEventFilters(EventFilterParams parameters)
    {
        AddPagination(parameters);
        Add("name", parameters.Name);
        Add("from", parameters.From);
        Add("to", parameters.To);

        return this;
    }

    public string Build(bool includeQuestionMarkWhenEmpty = false) =>
        _values.Count == 0
            ? includeQuestionMarkWhenEmpty ? "?" : ""
            : $"?{string.Join("&", _values)}";
}

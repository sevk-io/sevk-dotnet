using Sevk.Types;

namespace Sevk.Resources;

public class ActivityResource
{
    private readonly SevkClient _client;

    public ActivityResource(SevkClient client) => _client = client;

    /// <summary>Lists activity.</summary>
    public async Task<ListResponse<ActivityItem>> ListAsync(ListActivityParams? parameters = null, CancellationToken cancellationToken = default)
    {
        if (parameters == null)
        {
            return await _client.GetAsync<ListResponse<ActivityItem>>($"/activity", cancellationToken);
        }

        var query = new QueryParameters()
            .AddPagination(parameters)
            .Add("eventType", parameters.EventType)
            .Add("action", parameters.Action is null ? null : string.Join(",", parameters.Action.Select(value => value.ToString().ToUpperInvariant())))
            .Add("from", parameters.From)
            .Add("to", parameters.To)
            .Build(includeQuestionMarkWhenEmpty: true);

        return await _client.GetAsync<ListResponse<ActivityItem>>($"/activity", query, cancellationToken);
    }

    /// <summary>Gets email totals and rates for the project.</summary>
    public async Task<ActivityStats> StatsAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<ActivityStats>($"/activity/stats", cancellationToken);
}

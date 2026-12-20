using Sevk.Types;

namespace Sevk.Resources;

public class BroadcastsResource
{
    private readonly SevkClient _client;

    public BroadcastsResource(SevkClient client) => _client = client;

    /// <summary>Lists broadcasts.</summary>
    public async Task<ListResponse<BroadcastSummary>> ListAsync(ListBroadcastsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = BuildBroadcastsQuery(parameters);

        return await _client.GetAsync<ListResponse<BroadcastSummary>>($"/broadcasts", query, cancellationToken);
    }

    private static string BuildBroadcastsQuery(ListBroadcastsParams? parameters)
    {
        if (parameters == null)
        {
            return "";
        }

        return new QueryParameters()
            .AddPagination(parameters)
            .Add("status", parameters.Status)
            .Build(includeQuestionMarkWhenEmpty: true);
    }

    /// <summary>Gets a broadcast.</summary>
    public async Task<Broadcast> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Broadcast>($"/broadcasts/{id}", cancellationToken);

    /// <summary>Gets the sending progress of a broadcast.</summary>
    public async Task<BroadcastStatus> StatusAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<BroadcastStatus>($"/broadcasts/{id}/status", cancellationToken);

    /// <summary>Lists the emails a broadcast produced.</summary>
    public async Task<ListResponse<BroadcastEmail>> EmailsAsync(string id, PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Build();

        return await _client.GetAsync<ListResponse<BroadcastEmail>>($"/broadcasts/{id}/emails", query, cancellationToken);
    }

    /// <summary>Estimates the cost of sending a broadcast.</summary>
    public async Task<BroadcastCostEstimate> EstimateCostAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<BroadcastCostEstimate>($"/broadcasts/{id}/estimate-cost", cancellationToken);

    /// <summary>Counts the recipients a broadcast target resolves to.</summary>
    public async Task<BroadcastRecipientEstimate> EstimateRecipientsAsync(BroadcastRecipientEstimateRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<BroadcastRecipientEstimate>($"/broadcasts/estimate-recipients", request, cancellationToken);

    /// <summary>Lists the broadcasts that are starting, sending or cancelling.</summary>
    public async Task<ListResponse<ActiveBroadcast>> ActiveAsync(PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Build();

        return await _client.GetAsync<ListResponse<ActiveBroadcast>>($"/broadcasts/active", query, cancellationToken);
    }

    /// <summary>Creates a draft broadcast.</summary>
    public async Task<BroadcastWithVariants> CreateAsync(CreateBroadcastRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PostAsync<BroadcastWithVariants>($"/broadcasts", request, cancellationToken);
    }

    /// <summary>Updates a draft broadcast.</summary>
    public async Task<BroadcastWithVariants> UpdateAsync(string id, UpdateBroadcastRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<BroadcastWithVariants>($"/broadcasts/{id}", request, cancellationToken);

    /// <summary>Deletes a broadcast.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/broadcasts/{id}", cancellationToken);

    /// <summary>Sends a broadcast now or at its scheduled time.</summary>
    public async Task<BroadcastSummary> SendAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<BroadcastSummary>($"/broadcasts/{id}/send", cancellationToken);

    /// <summary>Cancels a scheduled, starting or sending broadcast.</summary>
    public async Task<BroadcastSummary> CancelAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<BroadcastSummary>($"/broadcasts/{id}/cancel", cancellationToken);

    /// <summary>Sends a test copy of a broadcast.</summary>
    public async Task<SendTestResponse> TestAsync(string id, SendTestRequest request, SendOptions? options = null, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<SendTestResponse>($"/broadcasts/{id}/test", request, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);

    /// <summary>Gets the analytics of a broadcast.</summary>
    public async Task<BroadcastAnalytics> AnalyticsAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<BroadcastAnalytics>($"/broadcasts/{id}/analytics", cancellationToken);

}

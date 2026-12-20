using Sevk.Types;

namespace Sevk.Resources;

public class WebhooksResource
{
    private readonly SevkClient _client;

    public WebhooksResource(SevkClient client) => _client = client;

    /// <summary>Rotates the signing secret of a webhook.</summary>
    public async Task<RotateWebhookResponse> RotateAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<RotateWebhookResponse>($"/webhooks/{id}/rotate", cancellationToken);

    /// <summary>Lists webhooks.</summary>
    public async Task<WebhookListResponse> ListAsync(PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Build();

        return await _client.GetAsync<WebhookListResponse>($"/webhooks", query, cancellationToken);
    }

    /// <summary>Gets a webhook.</summary>
    public async Task<Webhook> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Webhook>($"/webhooks/{id}", cancellationToken);

    /// <summary>Creates a webhook.</summary>
    public async Task<CreatedWebhook> CreateAsync(CreateWebhookRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PostAsync<CreatedWebhook>($"/webhooks", request, cancellationToken);
    }

    /// <summary>Updates a webhook.</summary>
    public async Task<Webhook> UpdateAsync(string id, UpdateWebhookRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PutAsync<Webhook>($"/webhooks/{id}", request, cancellationToken);
    }

    /// <summary>Deletes a webhook.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/webhooks/{id}", cancellationToken);

    /// <summary>Sends a test delivery to a webhook.</summary>
    public async Task<WebhookTestResponse> TestAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<WebhookTestResponse>($"/webhooks/{id}/test", cancellationToken);

    /// <summary>Lists the event types a webhook can subscribe to.</summary>
    public async Task<WebhookEventsResponse> EventsAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<WebhookEventsResponse>($"/webhooks/events", cancellationToken);
}

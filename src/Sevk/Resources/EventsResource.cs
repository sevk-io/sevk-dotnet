using Sevk.Types;

namespace Sevk.Resources;

public class EventsResource
{
    private readonly SevkClient _client;

    public EventNamesResource Names { get; }

    public EventsResource(SevkClient client)
    {
        _client = client;
        Names = new EventNamesResource(client);
    }

    /// <summary>Records an event.</summary>
    public async Task<SendEventResponse> SendAsync(SendEventRequest request, SendOptions? options = null, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<SendEventResponse>($"/events", request, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);

    /// <summary>Records up to 500 events in one request.</summary>
    public async Task<SendBatchResponse> SendBatchAsync(SendEventBatchRequest request, SendOptions? options = null, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<SendBatchResponse>($"/events/batch", request, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);

    /// <summary>Shows what workflows would do with an event without recording it.</summary>
    public async Task<SimulateEventResponse> SimulateAsync(SendEventRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<SimulateEventResponse>($"/events/simulate", request, cancellationToken);

    /// <summary>Lists events.</summary>
    public async Task<ListResponse<ContactEvent>> ListAsync(ListEventsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddEventFilters(parameters)
                .Add("contactId", parameters.ContactId)
                .Build();

        return await _client.GetAsync<ListResponse<ContactEvent>>($"/events", query, cancellationToken);
    }

    /// <summary>Gets an event.</summary>
    public async Task<ContactEvent> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<ContactEvent>($"/events/{id}", cancellationToken);
}

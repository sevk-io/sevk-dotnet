using Sevk.Types;

namespace Sevk.Resources;

public class SubscriptionsResource
{
    private readonly SevkClient _client;

    public SubscriptionsResource(SevkClient client) => _client = client;

    /// <summary>Subscribes a contact, creating it if it does not exist.</summary>
    public async Task<SubscribeResponse> SubscribeAsync(SubscribeRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<SubscribeResponse>($"/subscriptions/subscribe", request, cancellationToken);

    /// <summary>Unsubscribes a contact from marketing email.</summary>
    public async Task<UnsubscribeResponse> UnsubscribeAsync(UnsubscribeRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PostAsync<UnsubscribeResponse>($"/subscriptions/unsubscribe", request, cancellationToken);
    }
}

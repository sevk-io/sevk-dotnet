using Sevk.Types;

namespace Sevk.Resources;

public class OutboundResource
{
    private readonly SevkClient _client;

    public OutboundResource(SevkClient client) => _client = client;

    /// <summary>Gets the outbound quota.</summary>
    public async Task<OutboundQuota> GetQuotaAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<OutboundQuota>($"/outbound-settings/quota", cancellationToken);

    /// <summary>Sets the outbound monthly limit.</summary>
    public async Task<OutboundQuota> UpdateQuotaAsync(UpdateOutboundQuotaRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<OutboundQuota>($"/outbound-settings/quota", request, cancellationToken);

    /// <summary>Resumes sending after a pause.</summary>
    public async Task<OutboundQuota> ResumeQuotaAsync(CancellationToken cancellationToken = default) =>
        await _client.PostAsync<OutboundQuota>($"/outbound-settings/quota/resume", cancellationToken);

    /// <summary>Resets the usage counted against the custom limit.</summary>
    public async Task<OutboundQuota> ResetLimitAsync(CancellationToken cancellationToken = default) =>
        await _client.PostAsync<OutboundQuota>($"/outbound-settings/quota/reset-limit", cancellationToken);

    /// <summary>Pauses transactional sending.</summary>
    public async Task<OutboundQuota> PauseQuotaAsync(CancellationToken cancellationToken = default) =>
        await _client.PostAsync<OutboundQuota>($"/outbound-settings/quota/pause", cancellationToken);
}

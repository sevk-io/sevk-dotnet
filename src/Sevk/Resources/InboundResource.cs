using Sevk.Types;

namespace Sevk.Resources;

public class InboundResource
{
    private readonly SevkClient _client;

    public InboundResource(SevkClient client) => _client = client;

    /// <summary>Lists received emails.</summary>
    public async Task<InboundListResponse> ListAsync(ListInboundParams? parameters = null, CancellationToken cancellationToken = default)
    {
        if (parameters == null)
        {
            return await _client.GetAsync<InboundListResponse>($"/inbound", cancellationToken);
        }

        var query = new QueryParameters()
            .AddPagination(parameters)
            .Add("status", parameters.Status)
            .Add("domainId", parameters.DomainId)
            .Add("broadcastId", parameters.BroadcastId)
            .Add("isSpam", parameters.IsSpam)
            .Add("isVirus", parameters.IsVirus)
            .Build();

        return await _client.GetAsync<InboundListResponse>($"/inbound", query, cancellationToken);
    }

    /// <summary>Gets a received email.</summary>
    public async Task<InboundEmail> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<InboundEmail>($"/inbound/{id}", cancellationToken);

    /// <summary>Deletes a received email.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/inbound/{id}", cancellationToken);

    /// <summary>Gets inbound totals.</summary>
    public async Task<InboundStats> StatsAsync(InboundStatsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .Add("domainId", parameters.DomainId)
                .Build();

        return await _client.GetAsync<InboundStats>($"/inbound/stats", query, cancellationToken);
    }

    /// <summary>Gets a download URL for an attachment.</summary>
    public async Task<InboundAttachmentDownload> DownloadAttachmentAsync(string emailId, string attachmentId, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<InboundAttachmentDownload>($"/inbound/{emailId}/attachments/{attachmentId}/download", cancellationToken);

    /// <summary>Lists inbound routes.</summary>
    public async Task<InboundRoutesListResponse> ListRoutesAsync(PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Build();

        return await _client.GetAsync<InboundRoutesListResponse>($"/inbound-settings/routes", query, cancellationToken);
    }

    /// <summary>Gets an inbound route.</summary>
    public async Task<InboundRoute> GetRouteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<InboundRoute>($"/inbound-settings/routes/{id}", cancellationToken);

    /// <summary>Creates an inbound route.</summary>
    public async Task<InboundRoute> CreateRouteAsync(CreateInboundRouteRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<InboundRoute>($"/inbound-settings/routes", request, cancellationToken);

    /// <summary>Updates an inbound route.</summary>
    public async Task<InboundRoute> UpdateRouteAsync(string id, UpdateInboundRouteRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<InboundRoute>($"/inbound-settings/routes/{id}", request, cancellationToken);

    /// <summary>Deletes an inbound route.</summary>
    public async Task<DeleteResponse> DeleteRouteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/inbound-settings/routes/{id}", cancellationToken);

    /// <summary>Lists blocked senders.</summary>
    public async Task<InboundBlocklistListResponse> ListBlocklistAsync(PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Build();

        return await _client.GetAsync<InboundBlocklistListResponse>($"/inbound-settings/blocklist", query, cancellationToken);
    }

    /// <summary>Blocks a sender.</summary>
    public async Task<InboundBlocklistEntry> AddBlocklistEntryAsync(AddInboundBlocklistRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<InboundBlocklistEntry>($"/inbound-settings/blocklist", request, cancellationToken);

    /// <summary>Unblocks a sender.</summary>
    public async Task<DeleteResponse> RemoveBlocklistEntryAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/inbound-settings/blocklist/{id}", cancellationToken);

    /// <summary>Gets the inbound quota.</summary>
    public async Task<InboundQuota> GetQuotaAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<InboundQuota>($"/inbound-settings/quota", cancellationToken);

    /// <summary>Sets the inbound monthly limit.</summary>
    public async Task<InboundQuota> UpdateQuotaAsync(UpdateInboundQuotaRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<InboundQuota>($"/inbound-settings/quota", request, cancellationToken);

    /// <summary>Resumes inbound after a quota pause.</summary>
    public async Task<InboundQuota> ResumeQuotaAsync(CancellationToken cancellationToken = default) =>
        await _client.PostAsync<InboundQuota>($"/inbound-settings/quota/resume", cancellationToken);

    /// <summary>Gets the inbound security settings of a domain.</summary>
    public async Task<InboundSecurityConfig> GetSecurityConfigAsync(string domainId, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<InboundSecurityConfig>($"/inbound-settings/security/{domainId}", cancellationToken);

    /// <summary>Updates the inbound security settings of a domain.</summary>
    public async Task<InboundSecurityConfig> UpdateSecurityConfigAsync(string domainId, UpdateInboundSecurityRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<InboundSecurityConfig>($"/inbound-settings/security/{domainId}", request, cancellationToken);
}

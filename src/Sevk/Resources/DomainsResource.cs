using Sevk.Types;

namespace Sevk.Resources;

public class DomainsResource
{
    private readonly SevkClient _client;

    public DomainsResource(SevkClient client) => _client = client;

    /// <summary>Lists domains.</summary>
    public async Task<DomainsResponse> ListAsync(ListDomainsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Add("verified", parameters.Verified)
                .Build();

        return await _client.GetAsync<DomainsResponse>($"/domains", query, cancellationToken);
    }

    /// <summary>Gets a domain.</summary>
    public async Task<DomainRead> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<DomainRead>($"/domains/{id}", cancellationToken);

    /// <summary>Adds a sending or receiving domain.</summary>
    public async Task<DomainRead> CreateAsync(CreateDomainRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<DomainRead>($"/domains", request, cancellationToken);

    /// <summary>Updates a domain.</summary>
    public async Task<DomainRead> UpdateAsync(string id, UpdateDomainRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<DomainRead>($"/domains/{id}", request, cancellationToken);

    /// <summary>Deletes a domain.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/domains/{id}", cancellationToken);

    /// <summary>Verifies the sending DNS records of a domain.</summary>
    public async Task<DomainRead> VerifyAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<DomainRead>($"/domains/{id}/verify", cancellationToken);

    /// <summary>Verifies the inbound MX record and the ownership TXT record of a domain.</summary>
    public async Task<InboundVerifyResult> VerifyInboundAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<InboundVerifyResult>($"/domains/{id}/inbound/verify", cancellationToken);

    /// <summary>Gets the DNS records a domain needs.</summary>
    public async Task<DnsRecordsResponse> DnsRecordsAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<DnsRecordsResponse>($"/domains/{id}/dns-records", cancellationToken);

    /// <summary>Lists the regions available for sending.</summary>
    public async Task<RegionsResponse> RegionsAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<RegionsResponse>($"/domains/regions", cancellationToken);
}

using Sevk.Types;

namespace Sevk.Resources;

public class AudiencesResource
{
    private readonly SevkClient _client;

    public AudiencesResource(SevkClient client) => _client = client;

    /// <summary>Lists audiences.</summary>
    public async Task<ListResponse<Audience>> ListAsync(ListParams? parameters = null, CancellationToken cancellationToken = default)
    {
        if (parameters == null)
        {
            return await _client.GetAsync<ListResponse<Audience>>($"/audiences", cancellationToken);
        }

        var query = new QueryParameters()
            .AddPagination(parameters)
            .Build(includeQuestionMarkWhenEmpty: true);

        return await _client.GetAsync<ListResponse<Audience>>($"/audiences", query, cancellationToken);
    }

    /// <summary>Gets an audience.</summary>
    public async Task<Audience> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Audience>($"/audiences/{id}", cancellationToken);

    /// <summary>Creates an audience.</summary>
    public async Task<AudienceMutationResponse> CreateAsync(CreateAudienceRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<AudienceMutationResponse>($"/audiences", request, cancellationToken);

    /// <summary>Updates an audience.</summary>
    public async Task<AudienceMutationResponse> UpdateAsync(string id, UpdateAudienceRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<AudienceMutationResponse>($"/audiences/{id}", request, cancellationToken);

    /// <summary>Adds contacts to an audience.</summary>
    public async Task<AddContactsResponse> AddContactsAsync(string id, AddContactsRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<AddContactsResponse>($"/audiences/{id}/contacts", request, cancellationToken);

    /// <summary>Removes a contact from an audience.</summary>
    public async Task<RemoveAudienceContactResponse> RemoveContactAsync(string id, string contactId, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<RemoveAudienceContactResponse>($"/audiences/{id}/contacts/{contactId}", cancellationToken);

    /// <summary>Deletes an audience and keeps its contacts.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/audiences/{id}", cancellationToken);

    /// <summary>Lists the contacts in an audience.</summary>
    public async Task<ListResponse<Contact>> ListContactsAsync(string id, ListAudienceContactsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = BuildAudienceContactsQuery(parameters);

        return await _client.GetAsync<ListResponse<Contact>>($"/audiences/{id}/contacts", query, cancellationToken);
    }

    private string BuildAudienceContactsQuery(ListAudienceContactsParams? parameters)
    {
        if (parameters == null)
        {
            return "";
        }

        return new QueryParameters()
            .AddPagination(parameters)
            .Add("subscribed", parameters.Subscribed)
            .Add("excludeTopicId", parameters.ExcludeTopicId)
            .Build(includeQuestionMarkWhenEmpty: true);
    }
}

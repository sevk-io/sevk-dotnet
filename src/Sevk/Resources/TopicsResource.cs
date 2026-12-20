using Sevk.Types;

namespace Sevk.Resources;

public class TopicsResource
{
    private readonly SevkClient _client;

    public TopicsResource(SevkClient client) => _client = client;

    /// <summary>Lists topics.</summary>
    public async Task<ListResponse<Topic>> ListAsync(AudienceScopedListParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = "";

        if (parameters != null)
        {
            query = new QueryParameters()
                .AddAudienceScopedList(parameters)
                .Build(includeQuestionMarkWhenEmpty: true);
        }

        return await _client.GetAsync<ListResponse<Topic>>($"/topics", query, cancellationToken);
    }

    /// <summary>Creates a topic.</summary>
    public async Task<TopicMutationResponse> CreateAsync(CreateTopicRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<TopicMutationResponse>($"/topics", request, cancellationToken);

    /// <summary>Gets a topic.</summary>
    public async Task<Topic> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Topic>($"/topics/{id}", cancellationToken);

    /// <summary>Updates a topic.</summary>
    public async Task<TopicMutationResponse> UpdateAsync(string id, UpdateTopicRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<TopicMutationResponse>($"/topics/{id}", request, cancellationToken);

    /// <summary>Deletes a topic.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/topics/{id}", cancellationToken);

    /// <summary>Adds contacts to a topic.</summary>
    public async Task<AddContactsResponse> AddContactsAsync(string id, AddContactsRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<AddContactsResponse>($"/topics/{id}/contacts", request, cancellationToken);

    /// <summary>Removes a contact from a topic.</summary>
    public async Task<RemoveTopicContactResponse> RemoveContactAsync(string id, string contactId, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<RemoveTopicContactResponse>($"/topics/{id}/contacts/{contactId}", cancellationToken);

    /// <summary>Lists the contacts in a topic.</summary>
    public async Task<ListResponse<Contact>> ListContactsAsync(string id, ListTopicContactsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = "";

        if (parameters != null)
        {
            query = new QueryParameters()
                .AddPagination(parameters)
                .Add("subscribed", parameters.Subscribed)
                .Build(includeQuestionMarkWhenEmpty: true);
        }

        return await _client.GetAsync<ListResponse<Contact>>($"/topics/{id}/contacts", query, cancellationToken);
    }
}

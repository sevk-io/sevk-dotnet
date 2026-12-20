using Sevk.Types;

namespace Sevk.Resources;

public class ContactsResource
{
    private readonly SevkClient _client;

    public ContactsResource(SevkClient client) => _client = client;

    /// <summary>Lists contacts.</summary>
    public async Task<ListResponse<Contact>> ListAsync(ListContactsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = BuildContactsQuery(parameters);

        return await _client.GetAsync<ListResponse<Contact>>($"/contacts", query, cancellationToken);
    }

    private string BuildContactsQuery(ListContactsParams? parameters)
    {
        if (parameters == null)
        {
            return "";
        }

        return new QueryParameters()
            .AddPagination(parameters)
            .Add("externalId", parameters.ExternalId)
            .Add("excludeAudienceId", parameters.ExcludeAudienceId)
            .Add("subscribed", parameters.Subscribed)
            .Build(includeQuestionMarkWhenEmpty: true);
    }

    /// <summary>Gets a contact.</summary>
    public async Task<Contact> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Contact>($"/contacts/{id}", cancellationToken);

    /// <summary>Creates a contact.</summary>
    public async Task<Contact> CreateAsync(CreateContactRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Contact>($"/contacts", request, cancellationToken);

    /// <summary>Updates a contact.</summary>
    public async Task<Contact> UpdateAsync(string id, UpdateContactRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<Contact>($"/contacts/{id}", request, cancellationToken);

    /// <summary>Deletes a contact.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/contacts/{id}", cancellationToken);

    /// <summary>Creates many contacts in one request.</summary>
    public async Task<ContactBatchResponse> CreateBatchAsync(CreateContactBatchRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<ContactBatchResponse>($"/contacts/batch", request, cancellationToken);

    /// <summary>Updates many contacts in one request, matched by email.</summary>
    public async Task<ContactBatchResponse> UpdateBatchAsync(UpdateContactBatchRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<ContactBatchResponse>($"/contacts/batch", request, cancellationToken);

    /// <summary>Lists the activity of a contact.</summary>
    public async Task<ListResponse<ActivityItem>> ActivityAsync(string id, ListContactActivityParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Add("from", parameters.From)
                .Add("to", parameters.To)
                .Build(includeQuestionMarkWhenEmpty: true);

        return await _client.GetAsync<ListResponse<ActivityItem>>($"/contacts/{id}/activity", query, cancellationToken);
    }

    /// <summary>Lists the events of a contact.</summary>
    public async Task<ListResponse<ContactEvent>> EventsAsync(string id, ListContactEventsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddEventFilters(parameters)
                .Build();

        return await _client.GetAsync<ListResponse<ContactEvent>>($"/contacts/{id}/events", query, cancellationToken);
    }
}

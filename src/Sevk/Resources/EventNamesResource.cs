using Sevk.Types;

namespace Sevk.Resources;

public class EventNamesResource
{
    private readonly SevkClient _client;

    public EventNamesResource(SevkClient client) => _client = client;

    /// <summary>Lists event definitions.</summary>
    public async Task<EventDefinitionListResponse> ListAsync(PaginationParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = "";

        if (parameters != null)
        {
            query = new QueryParameters()
                .AddPagination(parameters)
                .Build(includeQuestionMarkWhenEmpty: true);
        }

        return await _client.GetAsync<EventDefinitionListResponse>($"/events/names", query, cancellationToken);
    }

    /// <summary>Gets an event definition.</summary>
    public async Task<EventDefinition> GetAsync(string name, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<EventDefinition>($"/events/names/{name}", cancellationToken);

    /// <summary>Creates an event definition.</summary>
    public async Task<EventDefinition> CreateAsync(CreateEventDefinitionRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<EventDefinition>($"/events/names", request, cancellationToken);

    /// <summary>Replaces the schema of an event definition.</summary>
    public async Task<EventDefinition> UpdateAsync(string name, UpdateEventDefinitionRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<EventDefinition>($"/events/names/{name}", request, cancellationToken);

    /// <summary>Deletes an event definition.</summary>
    public async Task<DeleteEventDefinitionResponse> DeleteAsync(string name, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteEventDefinitionResponse>($"/events/names/{name}", cancellationToken);
}

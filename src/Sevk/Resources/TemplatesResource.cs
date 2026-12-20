using Sevk.Types;

namespace Sevk.Resources;

public class TemplatesResource
{
    private readonly SevkClient _client;

    public TemplatesResource(SevkClient client) => _client = client;

    /// <summary>Lists templates.</summary>
    public async Task<ListResponse<Template>> ListAsync(ListParams? parameters = null, CancellationToken cancellationToken = default)
    {
        if (parameters == null)
        {
            return await _client.GetAsync<ListResponse<Template>>($"/templates", cancellationToken);
        }

        var query = new QueryParameters()
            .AddPagination(parameters)
            .Build(includeQuestionMarkWhenEmpty: true);

        return await _client.GetAsync<ListResponse<Template>>($"/templates", query, cancellationToken);
    }

    /// <summary>Gets a template.</summary>
    public async Task<Template> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Template>($"/templates/{id}", cancellationToken);

    /// <summary>Creates a template.</summary>
    public async Task<Template> CreateAsync(CreateTemplateRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Template>($"/templates", request, cancellationToken);

    /// <summary>Updates a template.</summary>
    public async Task<Template> UpdateAsync(string id, UpdateTemplateRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<Template>($"/templates/{id}", request, cancellationToken);

    /// <summary>Duplicates a template.</summary>
    public async Task<Template> DuplicateAsync(string id, DuplicateTemplateRequest? request = null, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Template>($"/templates/{id}/duplicate", request, cancellationToken);

    /// <summary>Deletes a template.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/templates/{id}", cancellationToken);
}

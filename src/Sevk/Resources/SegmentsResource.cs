using Sevk.Types;

namespace Sevk.Resources;

public class SegmentsResource
{
    private readonly SevkClient _client;

    public SegmentsResource(SevkClient client) => _client = client;

    /// <summary>Lists segments.</summary>
    public async Task<ListResponse<Segment>> ListAsync(AudienceScopedListParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = "";

        if (parameters != null)
        {
            query = new QueryParameters()
                .AddAudienceScopedList(parameters)
                .Build(includeQuestionMarkWhenEmpty: true);
        }

        return await _client.GetAsync<ListResponse<Segment>>($"/segments", query, cancellationToken);
    }

    /// <summary>Creates a segment.</summary>
    public async Task<Segment> CreateAsync(CreateSegmentRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PostAsync<Segment>($"/segments", request, cancellationToken);
    }

    /// <summary>Previews the contacts a set of rules matches without saving a segment.</summary>
    public async Task<PreviewSegmentResponse> PreviewAsync(PreviewSegmentRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PostAsync<PreviewSegmentResponse>($"/segments/preview", request, cancellationToken);
    }

    /// <summary>Gets a segment.</summary>
    public async Task<Segment> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Segment>($"/segments/{id}", cancellationToken);

    /// <summary>Updates a segment.</summary>
    public async Task<Segment> UpdateAsync(string id, UpdateSegmentRequest request, CancellationToken cancellationToken = default)
    {
        return await _client.PutAsync<Segment>($"/segments/{id}", request, cancellationToken);
    }

    /// <summary>Deletes a segment.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/segments/{id}", cancellationToken);

    /// <summary>Recounts the contacts in a segment.</summary>
    public async Task<CalculateSegmentResponse> CalculateAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<CalculateSegmentResponse>($"/segments/{id}/calculate", cancellationToken);
}

using Sevk.Types;

namespace Sevk.Resources;

public class WorkflowsResource
{
    private readonly SevkClient _client;

    public WorkflowExecutionsResource Executions { get; }

    public WorkflowsResource(SevkClient client)
    {
        _client = client;
        Executions = new WorkflowExecutionsResource(client);
    }

    /// <summary>Lists workflows.</summary>
    public async Task<ListResponse<WorkflowSummary>> ListAsync(ListWorkflowsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Add("status", parameters.Status)
                .Build();

        return await _client.GetAsync<ListResponse<WorkflowSummary>>($"/workflows", query, cancellationToken);
    }

    /// <summary>Creates a draft workflow.</summary>
    public async Task<Workflow> CreateAsync(CreateWorkflowRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows", request, cancellationToken);

    /// <summary>Gets a workflow.</summary>
    public async Task<WorkflowDetail> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<WorkflowDetail>($"/workflows/{id}", cancellationToken);

    /// <summary>Updates the draft of a workflow.</summary>
    public async Task<Workflow> UpdateAsync(string id, UpdateWorkflowRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<Workflow>($"/workflows/{id}", request, cancellationToken);

    /// <summary>Deletes a workflow.</summary>
    public async Task<DeleteResponse> DeleteAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.DeleteAsync<DeleteResponse>($"/workflows/{id}", cancellationToken);

    /// <summary>Duplicates a workflow into a new draft.</summary>
    public async Task<Workflow> DuplicateAsync(string id, DuplicateWorkflowRequest? request = null, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows/{id}/duplicate", request, cancellationToken);

    /// <summary>Publishes the draft of a workflow.</summary>
    public async Task<Workflow> PublishAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows/{id}/publish", cancellationToken);

    /// <summary>Pauses a workflow.</summary>
    public async Task<Workflow> PauseAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows/{id}/pause", cancellationToken);

    /// <summary>Resumes a paused workflow.</summary>
    public async Task<Workflow> ResumeAsync(string id, ResumeWorkflowRequest request, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows/{id}/resume", request, cancellationToken);

    /// <summary>Archives a workflow.</summary>
    public async Task<Workflow> ArchiveAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Workflow>($"/workflows/{id}/archive", cancellationToken);

    /// <summary>Gets the counters of a workflow.</summary>
    public async Task<WorkflowStats> StatsAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<WorkflowStats>($"/workflows/{id}/stats", cancellationToken);
}

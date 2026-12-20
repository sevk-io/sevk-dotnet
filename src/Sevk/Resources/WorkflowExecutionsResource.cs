using Sevk.Types;

namespace Sevk.Resources;

public class WorkflowExecutionsResource
{
    private readonly SevkClient _client;

    public WorkflowExecutionsResource(SevkClient client) => _client = client;

    /// <summary>Lists the executions of a workflow.</summary>
    public async Task<ListResponse<WorkflowExecution>> ListAsync(string workflowId, ListWorkflowExecutionsParams? parameters = null, CancellationToken cancellationToken = default)
    {
        var query = parameters is null
            ? ""
            : new QueryParameters()
                .AddPagination(parameters)
                .Add("status", parameters.Status)
                .Build();

        return await _client.GetAsync<ListResponse<WorkflowExecution>>($"/workflows/{workflowId}/executions", query, cancellationToken);
    }

    /// <summary>Gets an execution.</summary>
    public async Task<WorkflowExecutionDetail> GetAsync(string workflowId, string executionId, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<WorkflowExecutionDetail>($"/workflows/{workflowId}/executions/{executionId}", cancellationToken);

    /// <summary>Cancels an execution.</summary>
    public async Task<WorkflowExecution> CancelAsync(string workflowId, string executionId, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<WorkflowExecution>($"/workflows/{workflowId}/executions/{executionId}/cancel", cancellationToken);

    /// <summary>Retries a failed execution.</summary>
    public async Task<WorkflowExecution> RetryAsync(string workflowId, string executionId, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<WorkflowExecution>($"/workflows/{workflowId}/executions/{executionId}/retry", cancellationToken);
}

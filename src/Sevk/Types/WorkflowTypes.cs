using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public abstract class WorkflowDefinition
{
    public EmailType EmailType { get; set; }
    public WorkflowTrigger Trigger { get; set; } = null!;
    public WorkflowEntry? Entry { get; set; }
    public List<WorkflowExitRule> ExitRules { get; set; } = new();
    public WorkflowTimezone? Timezone { get; set; }
    public WorkflowSendWindow? SendWindow { get; set; }
    public List<WorkflowStep> Steps { get; set; } = new();
    public List<WorkflowEdge> Edges { get; set; } = new();
    public Dictionary<string, WorkflowLayoutPosition>? Layout { get; set; }
}

public class Workflow : WorkflowDefinition
{
    public string Id { get; set; } = "";
    public string ProjectId { get; set; } = "";
    public string Name { get; set; } = "";
    public WorkflowStatus Status { get; set; }
    public bool IgnoreFrequencyLimit { get; set; }
    public string? AudienceId { get; set; }
    public string? TopicId { get; set; }
    public string? PublishedVersionId { get; set; }
    public DateTimeOffset? FirstExecutionAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class WorkflowSummary : Workflow
{
    public int BlockedExecutionCount { get; set; }
    public EmailType? PublishedEmailType { get; set; }
}

public class WorkflowPublishedVersion : WorkflowDefinition
{
    public string Id { get; set; } = "";
    public int Number { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class WorkflowDetail : WorkflowSummary
{
    public bool HasUnpublishedChanges { get; set; }
    public WorkflowPublishedVersion? PublishedVersion { get; set; }
}

public class CreateWorkflowRequest
{
    public CreateWorkflowRequest(string name, WorkflowTrigger trigger)
    {
        Name = name;
        Trigger = trigger;
    }

    public string Name { get; set; }
    public EmailType? EmailType { get; set; }
    public bool? IgnoreFrequencyLimit { get; set; }
    public WorkflowTrigger Trigger { get; set; }
    public WorkflowEntry? Entry { get; set; }
    public List<WorkflowExitRule>? ExitRules { get; set; }
    public WorkflowTimezone? Timezone { get; set; }
    public WorkflowSendWindow? SendWindow { get; set; }
    public List<WorkflowStep>? Steps { get; set; }
    public List<WorkflowEdge>? Edges { get; set; }
    public Dictionary<string, WorkflowLayoutPosition>? Layout { get; set; }
    public string? AudienceId { get; set; }
    public string? TopicId { get; set; }
}

public class UpdateWorkflowRequest
{
    public string? Name { get; set; }
    public EmailType? EmailType { get; set; }
    public bool? IgnoreFrequencyLimit { get; set; }
    public WorkflowTrigger? Trigger { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<WorkflowEntry> Entry { get; set; }
    public List<WorkflowExitRule>? ExitRules { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<WorkflowTimezone> Timezone { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<WorkflowSendWindow> SendWindow { get; set; }
    public List<WorkflowStep>? Steps { get; set; }
    public List<WorkflowEdge>? Edges { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<Dictionary<string, WorkflowLayoutPosition>> Layout { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> AudienceId { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<string> TopicId { get; set; }
    public string? ExpectedUpdatedAt { get; set; }
}

public class DuplicateWorkflowRequest
{
    public string? Name { get; set; }
}

public class ResumeWorkflowRequest
{
    public ResumeWorkflowRequest(WorkflowPendingAction pending)
    {
        Pending = pending;
    }

    public WorkflowPendingAction Pending { get; set; }
}

public sealed class ListWorkflowsParams : SearchableParams
{
    public WorkflowStatus? Status { get; set; }
}

public class WorkflowVariantStats
{
    public string Variant { get; set; } = "";
    public Dictionary<string, int> Metrics { get; set; } = new();
}

public class WorkflowStepStats
{
    public string StepKey { get; set; } = "";
    public Dictionary<string, int> Metrics { get; set; } = new();
    public List<WorkflowVariantStats> Variants { get; set; } = new();
    public string? Winner { get; set; }
}

public class WorkflowStats
{
    public string WorkflowId { get; set; } = "";
    public Dictionary<string, int> Totals { get; set; } = new();
    public List<WorkflowStepStats> Steps { get; set; } = new();
}

public class WorkflowExecution
{
    public string Id { get; set; } = "";
    public string WorkflowId { get; set; } = "";
    public string? WorkflowVersionId { get; set; }
    public string ContactId { get; set; } = "";
    public string? ContactEmail { get; set; }
    public string? TriggerEventId { get; set; }
    public WorkflowExecutionStatus Status { get; set; }
    public string? CurrentStepKey { get; set; }
    public DateTimeOffset? ResumeAt { get; set; }
    public string? WaitEventName { get; set; }
    public string? PendingEdge { get; set; }
    public string EntryKey { get; set; } = "";
    public bool IsTest { get; set; }
    public Dictionary<string, JsonElement> Context { get; set; } = new();
    public int Depth { get; set; }
    public string? BlockedReason { get; set; }
    public DateTimeOffset? BlockedAt { get; set; }
    public string? ExitReason { get; set; }
    public string? Error { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class WorkflowExecutionStep
{
    public string Id { get; set; } = "";
    public string ExecutionId { get; set; } = "";
    public string StepKey { get; set; } = "";
    public string Type { get; set; } = "";
    public WorkflowExecutionStepStatus Status { get; set; }
    public string? SkipReason { get; set; }
    public int AttemptCount { get; set; }
    public DateTimeOffset StartedAt { get; set; }
    public DateTimeOffset? CompletedAt { get; set; }
    public JsonElement? Output { get; set; }
    public string? Error { get; set; }
}

public class WorkflowExecutionDetail : WorkflowExecution
{
    public List<WorkflowExecutionStep> Steps { get; set; } = new();
}

public sealed class ListWorkflowExecutionsParams : PaginatedParams
{
    public WorkflowExecutionStatus? Status { get; set; }
}

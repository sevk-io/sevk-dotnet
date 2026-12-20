using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class WorkflowRule
{
    public WorkflowRule(string field, WorkflowRuleOperator @operator)
    {
        Field = field;
        Operator = @operator;
    }

    public string Field { get; set; }
    [JsonRequired]
    public WorkflowRuleOperator Operator { get; set; }
    [JsonConverter(typeof(JsonValueConverter))]
    public object? Value { get; set; }
    public string? GroupId { get; set; }
    public WorkflowLogicalOperator? GroupOperator { get; set; }
}

public class WorkflowRuleGroup
{
    public WorkflowRuleGroup(string id, WorkflowLogicalOperator @operator)
    {
        Id = id;
        Operator = @operator;
    }

    public string Id { get; set; }
    [JsonRequired]
    public WorkflowLogicalOperator Operator { get; set; }
}

public class WorkflowRuleSet
{
    public List<WorkflowRule>? Rules { get; set; }
    public WorkflowLogicalOperator? Operator { get; set; }
    public List<WorkflowRuleGroup>? Groups { get; set; }
}

public class WorkflowTrigger
{
    public WorkflowTrigger(WorkflowTriggerType type)
    {
        Type = type;
    }

    [JsonRequired]
    public WorkflowTriggerType Type { get; set; }
    public string? EventName { get; set; }
    public WorkflowRuleSet? Filter { get; set; }
    public string? SegmentId { get; set; }
    public WorkflowSegmentTransition? Transition { get; set; }
    public string? Field { get; set; }
    public string? Offset { get; set; }
    public WorkflowDateRepeat? Repeat { get; set; }
    public string? Time { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<JsonElement?> From { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
    public Optional<JsonElement?> To { get; set; }
}

public class WorkflowEntry
{
    public WorkflowEntryMode? Mode { get; set; }
    public string? Key { get; set; }
    public string? Window { get; set; }
}

public class WorkflowExitRule
{
    public string? EventName { get; set; }
    public WorkflowRuleSet? Filter { get; set; }
    public string? Match { get; set; }
}

public class WorkflowTimezone
{
    public string? Zone { get; set; }
    public string? Field { get; set; }
}

public class WorkflowSendWindow
{
    public List<WorkflowWeekday>? Days { get; set; }
    public string? Start { get; set; }
    public string? End { get; set; }
}

public class WorkflowLayoutPosition
{
    public WorkflowLayoutPosition(double x, double y)
    {
        X = x;
        Y = y;
    }

    public double X { get; set; }
    public double Y { get; set; }
}

public class WorkflowSplitVariant
{
    public WorkflowSplitVariant(string key, double weight)
    {
        Key = key;
        Weight = weight;
    }

    public string Key { get; set; }
    public double Weight { get; set; }
}

public class WorkflowSplitWinner
{
    public WorkflowSplitWinner(WorkflowSplitMetric metric, double sampleSize)
    {
        Metric = metric;
        SampleSize = sampleSize;
    }

    [JsonRequired]
    public WorkflowSplitMetric Metric { get; set; }
    public double SampleSize { get; set; }
}

public class WorkflowStepConfig
{
    public string? TemplateId { get; set; }
    public string? From { get; set; }
    public string? Subject { get; set; }
    public string? ReplyTo { get; set; }
    public bool? IgnoreSendWindow { get; set; }
    public string? Duration { get; set; }
    public string? Until { get; set; }
    public string? Offset { get; set; }
    public string? Time { get; set; }
    public string? EventName { get; set; }
    public string? Timeout { get; set; }
    public WorkflowRuleSet? Filter { get; set; }
    public string? Match { get; set; }
    public string? EmailStep { get; set; }
    public List<WorkflowRule>? Rules { get; set; }
    public WorkflowLogicalOperator? Operator { get; set; }
    public List<WorkflowRuleGroup>? Groups { get; set; }
    public Dictionary<string, object?>? Data { get; set; }
    public bool? Subscribed { get; set; }
    public string? AudienceId { get; set; }
    public List<WorkflowSplitVariant>? Variants { get; set; }
    public WorkflowSplitWinner? Winner { get; set; }
    public string? Url { get; set; }
    public WorkflowWebhookMethod? Method { get; set; }
    public Dictionary<string, string?>? Headers { get; set; }
    [JsonConverter(typeof(JsonValueConverter))]
    public object? Body { get; set; }
    public WorkflowWebhookFailure? OnFailure { get; set; }
    public string? Reason { get; set; }
}

public class WorkflowStep
{
    public WorkflowStep(string key, WorkflowStepType type)
    {
        Key = key;
        Type = type;
    }

    public string Key { get; set; }
    [JsonRequired]
    public WorkflowStepType Type { get; set; }
    public WorkflowStepConfig? Config { get; set; }
}

public class WorkflowEdge
{
    public WorkflowEdge(string from, string to, string type)
    {
        From = from;
        To = to;
        Type = type;
    }

    public string From { get; set; }
    public string To { get; set; }
    public string Type { get; set; }
}

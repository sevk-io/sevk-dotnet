using System.Text.Json;
using System.Text.Json.Serialization;

namespace Sevk.Types;

public class Segment
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public List<SegmentRule> Rules { get; set; } = new();
    public LogicalOperator Operator { get; set; } = LogicalOperator.And;
    public List<string> LimitToTopics { get; set; } = new();
    public List<SegmentGroup>? Groups { get; set; }
    public string AudienceId { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public DateTimeOffset? LastRunAt { get; set; }
    public int? LastRunCount { get; set; }
}

public class SegmentRule
{
    public SegmentRule()
    {
    }

    public SegmentRule(string field, SegmentRuleOperator @operator, object? value)
    {
        Field = field;
        Operator = @operator;
        Value = value;
    }

    public string Field { get; set; } = "";
    [JsonRequired]
    public SegmentRuleOperator Operator { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    [JsonRequired]
    [JsonConverter(typeof(JsonValueConverter))]
    public object? Value { get; set; }
    public string? GroupId { get; set; }
    public LogicalOperator? GroupOperator { get; set; }
}

public class SegmentGroup
{
    public SegmentGroup()
    {
    }

    public SegmentGroup(string id, LogicalOperator @operator)
    {
        Id = id;
        Operator = @operator;
    }

    public string Id { get; set; } = "";
    [JsonRequired]
    public LogicalOperator Operator { get; set; }
}

public class PreviewSegmentContact : ContactSummary
{
    public Dictionary<string, JsonElement>? Data { get; set; }
}

public class PreviewSegmentResponse
{
    public int ContactsCount { get; set; }
    public List<PreviewSegmentContact> Contacts { get; set; } = new();
}

public class CalculateSegmentResponse
{
    public int ContactsCount { get; set; }
    public string SegmentId { get; set; } = "";
    public string SegmentName { get; set; } = "";
    public DateTimeOffset LastRunAt { get; set; }
}

public class CreateSegmentRequest : SegmentFields
{
    public CreateSegmentRequest()
    {
    }

    public CreateSegmentRequest(string audienceId, string name, List<SegmentRule> rules, LogicalOperator @operator)
        : base(audienceId, rules, @operator)
    {
        Name = name;
    }

    public string Name { get; set; } = "";
}

public class UpdateSegmentRequest
{
    public string? Name { get; set; }
    public List<SegmentRule>? Rules { get; set; }
    public LogicalOperator? Operator { get; set; }
    public List<string>? LimitToTopics { get; set; }
    public List<SegmentGroup>? Groups { get; set; }
    public bool? TriggerWorkflows { get; set; }
}

public abstract class SegmentFields
{
    protected SegmentFields()
    {
    }

    protected SegmentFields(string audienceId, List<SegmentRule> rules, LogicalOperator @operator)
    {
        AudienceId = audienceId;
        Rules = rules;
        Operator = @operator;
    }

    public string AudienceId { get; set; } = "";
    public List<SegmentRule> Rules { get; set; } = new();
    public LogicalOperator Operator { get; set; }
    public List<string>? LimitToTopics { get; set; }
    public List<SegmentGroup>? Groups { get; set; }
}

public class PreviewSegmentRequest : SegmentFields
{
    public PreviewSegmentRequest()
    {
    }

    public PreviewSegmentRequest(string audienceId, List<SegmentRule> rules, LogicalOperator @operator)
        : base(audienceId, rules, @operator)
    {
    }
}

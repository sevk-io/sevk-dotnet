using System.Runtime.Serialization;
using System.Text.Json.Serialization;

namespace Sevk.Types;

[JsonConverter(typeof(SevkEnumJsonConverter<AudienceVisibility>))]
public enum AudienceVisibility
{
    [EnumMember(Value = "PUBLIC")] Public,
    [EnumMember(Value = "PRIVATE")] Private
}

[JsonConverter(typeof(SevkEnumJsonConverter<ContentStyle>))]
public enum ContentStyle
{
    [EnumMember(Value = "HTML")] Html,
    [EnumMember(Value = "MARKUP")] Markup
}

[JsonConverter(typeof(SevkEnumJsonConverter<BroadcastLifecycleStatus>))]
public enum BroadcastLifecycleStatus
{
    [EnumMember(Value = "DRAFT")] Draft,
    [EnumMember(Value = "SCHEDULED")] Scheduled,
    [EnumMember(Value = "STARTING")] Starting,
    [EnumMember(Value = "SENDING")] Sending,
    [EnumMember(Value = "SENT")] Sent,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "CANCELLING")] Cancelling,
    [EnumMember(Value = "CANCELLED")] Cancelled
}

[JsonConverter(typeof(SevkEnumJsonConverter<BroadcastTargetType>))]
public enum BroadcastTargetType
{
    [EnumMember(Value = "ALL")] All,
    [EnumMember(Value = "AUDIENCE")] Audience,
    [EnumMember(Value = "TOPIC")] Topic,
    [EnumMember(Value = "SEGMENT")] Segment
}

[JsonConverter(typeof(SevkEnumJsonConverter<AbTestMetric>))]
public enum AbTestMetric
{
    [EnumMember(Value = "OPEN_RATE")] OpenRate,
    [EnumMember(Value = "CLICK_RATE")] ClickRate
}

[JsonConverter(typeof(SevkEnumJsonConverter<AbTestStatus>))]
public enum AbTestStatus
{
    [EnumMember(Value = "SCHEDULED")] Scheduled,
    [EnumMember(Value = "TESTING")] Testing,
    [EnumMember(Value = "EVALUATING")] Evaluating,
    [EnumMember(Value = "ROLLING_OUT")] RollingOut,
    [EnumMember(Value = "COMPLETED")] Completed,
    [EnumMember(Value = "FAILED")] Failed
}

[JsonConverter(typeof(SevkEnumJsonConverter<LogicalOperator>))]
public enum LogicalOperator
{
    [EnumMember(Value = "AND")] And,
    [EnumMember(Value = "OR")] Or
}

[JsonConverter(typeof(SevkEnumJsonConverter<SegmentRuleOperator>))]
public enum SegmentRuleOperator
{
    [EnumMember(Value = "EQUALS")] Equals,
    [EnumMember(Value = "NOT_EQUALS")] NotEquals,
    [EnumMember(Value = "CONTAINS")] Contains,
    [EnumMember(Value = "NOT_CONTAINS")] NotContains,
    [EnumMember(Value = "STARTS_WITH")] StartsWith,
    [EnumMember(Value = "ENDS_WITH")] EndsWith,
    [EnumMember(Value = "GREATER_THAN")] GreaterThan,
    [EnumMember(Value = "LESS_THAN")] LessThan,
    [EnumMember(Value = "GREATER_OR_EQUAL")] GreaterOrEqual,
    [EnumMember(Value = "LESS_OR_EQUAL")] LessOrEqual,
    [EnumMember(Value = "IS_EMPTY")] IsEmpty,
    [EnumMember(Value = "IS_NOT_EMPTY")] IsNotEmpty,
    [EnumMember(Value = "IN")] In,
    [EnumMember(Value = "NOT_IN")] NotIn
}

[JsonConverter(typeof(SevkEnumJsonConverter<TlsPolicy>))]
public enum TlsPolicy
{
    [EnumMember(Value = "OPTIONAL")] Optional,
    [EnumMember(Value = "REQUIRE")] Require
}

[JsonConverter(typeof(SevkEnumJsonConverter<DnsRecordType>))]
public enum DnsRecordType
{
    [EnumMember(Value = "CNAME")] Cname,
    [EnumMember(Value = "TXT")] Txt,
    [EnumMember(Value = "MX")] Mx
}

[JsonConverter(typeof(SevkEnumJsonConverter<EmailStatus>))]
public enum EmailStatus
{
    [EnumMember(Value = "PENDING")] Pending,
    [EnumMember(Value = "SCHEDULED")] Scheduled,
    [EnumMember(Value = "SENT")] Sent,
    [EnumMember(Value = "DELIVERED")] Delivered,
    [EnumMember(Value = "BOUNCED")] Bounced,
    [EnumMember(Value = "OPENED")] Opened,
    [EnumMember(Value = "COMPLAINT")] Complaint,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "SUPPRESSED")] Suppressed,
    [EnumMember(Value = "CANCELLED")] Cancelled
}

[JsonConverter(typeof(SevkEnumJsonConverter<BroadcastEmailStatus>))]
public enum BroadcastEmailStatus
{
    [EnumMember(Value = "PENDING")] Pending,
    [EnumMember(Value = "SENT")] Sent,
    [EnumMember(Value = "DELIVERED")] Delivered,
    [EnumMember(Value = "BOUNCED")] Bounced,
    [EnumMember(Value = "OPENED")] Opened,
    [EnumMember(Value = "COMPLAINT")] Complaint,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "SUPPRESSED")] Suppressed
}

[JsonConverter(typeof(SevkEnumJsonConverter<EmailType>))]
public enum EmailType
{
    [EnumMember(Value = "MARKETING")] Marketing,
    [EnumMember(Value = "TRANSACTIONAL")] Transactional
}

[JsonConverter(typeof(SevkEnumJsonConverter<InboundEmailStatus>))]
public enum InboundEmailStatus
{
    [EnumMember(Value = "RECEIVED")] Received,
    [EnumMember(Value = "PROCESSED")] Processed,
    [EnumMember(Value = "BOUNCED")] Bounced,
    [EnumMember(Value = "BLOCKED")] Blocked,
    [EnumMember(Value = "FAILED")] Failed
}

[JsonConverter(typeof(SevkEnumJsonConverter<InboundBlocklistType>))]
public enum InboundBlocklistType
{
    [EnumMember(Value = "EMAIL")] Email,
    [EnumMember(Value = "DOMAIN")] Domain,
    [EnumMember(Value = "IP")] Ip
}

[JsonConverter(typeof(SevkEnumJsonConverter<ContactUnsubscribeActor>))]
public enum ContactUnsubscribeActor
{
    [EnumMember(Value = "USER")] User,
    [EnumMember(Value = "API")] Api,
    [EnumMember(Value = "ADMIN")] Admin,
    [EnumMember(Value = "BOUNCE")] Bounce,
    [EnumMember(Value = "COMPLAINT")] Complaint
}

[JsonConverter(typeof(SevkEnumJsonConverter<ActivityAction>))]
public enum ActivityAction
{
    [EnumMember(Value = "REQUESTED")] Requested,
    [EnumMember(Value = "SENT")] Sent,
    [EnumMember(Value = "DELIVERED")] Delivered,
    [EnumMember(Value = "OPENED")] Opened,
    [EnumMember(Value = "CLICKED")] Clicked,
    [EnumMember(Value = "BOUNCED")] Bounced,
    [EnumMember(Value = "COMPLAINT")] Complaint,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "SUBSCRIBED")] Subscribed,
    [EnumMember(Value = "UNSUBSCRIBED")] Unsubscribed,
    [EnumMember(Value = "DELAYED")] Delayed,
    [EnumMember(Value = "REJECTED")] Rejected
}

[JsonConverter(typeof(SevkEnumJsonConverter<WebhookEventCategory>))]
public enum WebhookEventCategory
{
    [EnumMember(Value = "EMAIL")] Email,
    [EnumMember(Value = "SUBSCRIPTION")] Subscription,
    [EnumMember(Value = "BROADCAST")] Broadcast,
    [EnumMember(Value = "WORKFLOW")] Workflow
}

[JsonConverter(typeof(SevkEnumJsonConverter<WebhookEventType>))]
public enum WebhookEventType
{
    [EnumMember(Value = "email.sent")] EmailSent,
    [EnumMember(Value = "email.delivered")] EmailDelivered,
    [EnumMember(Value = "email.opened")] EmailOpened,
    [EnumMember(Value = "email.clicked")] EmailClicked,
    [EnumMember(Value = "email.bounced")] EmailBounced,
    [EnumMember(Value = "email.complained")] EmailComplained,
    [EnumMember(Value = "email.rejected")] EmailRejected,
    [EnumMember(Value = "email.delayed")] EmailDelayed,
    [EnumMember(Value = "email.rendering_failed")] EmailRenderingFailed,
    [EnumMember(Value = "contact.subscribed")] ContactSubscribed,
    [EnumMember(Value = "contact.unsubscribed")] ContactUnsubscribed,
    [EnumMember(Value = "broadcast.started")] BroadcastStarted,
    [EnumMember(Value = "broadcast.finished")] BroadcastFinished,
    [EnumMember(Value = "workflow.execution.started")] WorkflowExecutionStarted,
    [EnumMember(Value = "workflow.execution.completed")] WorkflowExecutionCompleted,
    [EnumMember(Value = "workflow.execution.exited")] WorkflowExecutionExited,
    [EnumMember(Value = "workflow.execution.failed")] WorkflowExecutionFailed,
    [EnumMember(Value = "workflow.execution.cancelled")] WorkflowExecutionCancelled,
    [EnumMember(Value = "email.received")] EmailReceived
}

[JsonConverter(typeof(SevkEnumJsonConverter<BroadcastStatusWarningType>))]
public enum BroadcastStatusWarningType
{
    [EnumMember(Value = "FAILED_EMAILS")] FailedEmails
}

[JsonConverter(typeof(SevkEnumJsonConverter<ActivityType>))]
public enum ActivityType
{
    [EnumMember(Value = "EMAIL")] Email,
    [EnumMember(Value = "SUBSCRIPTION")] Subscription
}

[JsonConverter(typeof(SevkEnumJsonConverter<EventSource>))]
public enum EventSource
{
    [EnumMember(Value = "API")] Api,
    [EnumMember(Value = "SYSTEM")] System
}

[JsonConverter(typeof(SevkEnumJsonConverter<EventDataType>))]
public enum EventDataType
{
    [EnumMember(Value = "STRING")] String,
    [EnumMember(Value = "NUMBER")] Number,
    [EnumMember(Value = "BOOLEAN")] Boolean,
    [EnumMember(Value = "DATE")] Date
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowStatus>))]
public enum WorkflowStatus
{
    [EnumMember(Value = "DRAFT")] Draft,
    [EnumMember(Value = "ACTIVE")] Active,
    [EnumMember(Value = "PAUSED")] Paused,
    [EnumMember(Value = "ARCHIVED")] Archived
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowStepType>))]
public enum WorkflowStepType
{
    [EnumMember(Value = "SEND_EMAIL")] SendEmail,
    [EnumMember(Value = "DELAY")] Delay,
    [EnumMember(Value = "WAIT_FOR_EVENT")] WaitForEvent,
    [EnumMember(Value = "CONDITION")] Condition,
    [EnumMember(Value = "UPDATE_CONTACT")] UpdateContact,
    [EnumMember(Value = "SPLIT")] Split,
    [EnumMember(Value = "WEBHOOK")] Webhook,
    [EnumMember(Value = "ADD_TO_AUDIENCE")] AddToAudience,
    [EnumMember(Value = "REMOVE_FROM_AUDIENCE")] RemoveFromAudience,
    [EnumMember(Value = "DELETE_CONTACT")] DeleteContact,
    [EnumMember(Value = "EXIT")] Exit
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowPendingAction>))]
public enum WorkflowPendingAction
{
    [EnumMember(Value = "SEND")] Send,
    [EnumMember(Value = "SKIP")] Skip
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowExecutionStatus>))]
public enum WorkflowExecutionStatus
{
    [EnumMember(Value = "RUNNING")] Running,
    [EnumMember(Value = "WAITING")] Waiting,
    [EnumMember(Value = "COMPLETED")] Completed,
    [EnumMember(Value = "EXITED")] Exited,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "CANCELLED")] Cancelled
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowExecutionStepStatus>))]
public enum WorkflowExecutionStepStatus
{
    [EnumMember(Value = "PENDING")] Pending,
    [EnumMember(Value = "COMPLETED")] Completed,
    [EnumMember(Value = "SKIPPED")] Skipped,
    [EnumMember(Value = "FAILED")] Failed,
    [EnumMember(Value = "TIMED_OUT")] TimedOut,
    [EnumMember(Value = "RECEIVED")] Received,
    [EnumMember(Value = "CANCELLED")] Cancelled
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowTriggerType>))]
public enum WorkflowTriggerType
{
    [EnumMember(Value = "EVENT")] Event,
    [EnumMember(Value = "SEGMENT")] Segment,
    [EnumMember(Value = "DATE")] Date,
    [EnumMember(Value = "CONTACT_UPDATED")] ContactUpdated
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowRuleOperator>))]
public enum WorkflowRuleOperator
{
    [EnumMember(Value = "EQUALS")] Equals,
    [EnumMember(Value = "NOT_EQUALS")] NotEquals,
    [EnumMember(Value = "CONTAINS")] Contains,
    [EnumMember(Value = "NOT_CONTAINS")] NotContains,
    [EnumMember(Value = "STARTS_WITH")] StartsWith,
    [EnumMember(Value = "ENDS_WITH")] EndsWith,
    [EnumMember(Value = "GREATER_THAN")] GreaterThan,
    [EnumMember(Value = "LESS_THAN")] LessThan,
    [EnumMember(Value = "GREATER_OR_EQUAL")] GreaterOrEqual,
    [EnumMember(Value = "LESS_OR_EQUAL")] LessOrEqual,
    [EnumMember(Value = "IS_EMPTY")] IsEmpty,
    [EnumMember(Value = "IS_NOT_EMPTY")] IsNotEmpty,
    [EnumMember(Value = "IN")] In,
    [EnumMember(Value = "NOT_IN")] NotIn
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowLogicalOperator>))]
public enum WorkflowLogicalOperator
{
    [EnumMember(Value = "AND")] And,
    [EnumMember(Value = "OR")] Or
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowSegmentTransition>))]
public enum WorkflowSegmentTransition
{
    [EnumMember(Value = "ENTERED")] Entered,
    [EnumMember(Value = "LEFT")] Left
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowDateRepeat>))]
public enum WorkflowDateRepeat
{
    [EnumMember(Value = "NONE")] None,
    [EnumMember(Value = "YEARLY")] Yearly
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowEntryMode>))]
public enum WorkflowEntryMode
{
    [EnumMember(Value = "ONCE")] Once,
    [EnumMember(Value = "EVERY")] Every,
    [EnumMember(Value = "THROTTLE")] Throttle
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowWeekday>))]
public enum WorkflowWeekday
{
    [EnumMember(Value = "MON")] Mon,
    [EnumMember(Value = "TUE")] Tue,
    [EnumMember(Value = "WED")] Wed,
    [EnumMember(Value = "THU")] Thu,
    [EnumMember(Value = "FRI")] Fri,
    [EnumMember(Value = "SAT")] Sat,
    [EnumMember(Value = "SUN")] Sun
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowSplitMetric>))]
public enum WorkflowSplitMetric
{
    [EnumMember(Value = "OPENED")] Opened,
    [EnumMember(Value = "CLICKED")] Clicked
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowWebhookMethod>))]
public enum WorkflowWebhookMethod
{
    [EnumMember(Value = "POST")] Post,
    [EnumMember(Value = "PUT")] Put,
    [EnumMember(Value = "PATCH")] Patch
}

[JsonConverter(typeof(SevkEnumJsonConverter<WorkflowWebhookFailure>))]
public enum WorkflowWebhookFailure
{
    [EnumMember(Value = "CONTINUE")] Continue,
    [EnumMember(Value = "FAIL")] Fail
}

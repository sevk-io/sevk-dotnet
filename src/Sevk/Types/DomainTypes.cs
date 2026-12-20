using System.Text.Json.Serialization;

namespace Sevk.Types;

public class DomainSummary
{
    public string Id { get; set; } = "";
    [JsonPropertyName("domain")]
    public string DomainName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? SenderName { get; set; }
    public string Region { get; set; } = "";
    public bool Verified { get; set; }
    public bool ClickTracking { get; set; }
    public bool OpenTracking { get; set; }
    [JsonPropertyName("tlsPolicy")]
    [JsonRequired]
    public TlsPolicy TlsPolicy { get; set; }
    [JsonPropertyName("inboundEnabled")]
    [JsonRequired]
    public bool InboundEnabled { get; set; }
    [JsonPropertyName("inboundVerified")]
    [JsonRequired]
    public bool InboundVerified { get; set; }
    public string InboundPrefix { get; set; } = "";
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    [JsonPropertyName("projectId")]
    public string ProjectId { get; set; } = "";
}

public class DomainRead : DomainSummary
{
    [JsonPropertyName("verificationToken")]
    public string? VerificationToken { get; set; }
    public List<string>? DkimTokens { get; set; }
    public List<DnsRecord>? DnsRecords { get; set; }
}

public class InboundMxRecord
{
    [JsonPropertyName("exchange")]
    public string Exchange { get; set; } = "";

    [JsonPropertyName("priority")]
    public int Priority { get; set; }
}

public class InboundVerifyResult : DomainRead
{
    [JsonPropertyName("inboundMxResolved")]
    public List<InboundMxRecord> InboundMxResolved { get; set; } = new();

    [JsonPropertyName("inboundExpectedTarget")]
    public string InboundExpectedTarget { get; set; } = "";
}

public class DomainsResponse : ListResponse<DomainSummary>
{
}

public class DnsRecord
{
    public DnsRecordType Type { get; set; }
    public string Name { get; set; } = "";
    public string Fqdn { get; set; } = "";
    public string Value { get; set; } = "";
}

public class DnsRecordsResponse
{
    public List<DnsRecord> Items { get; set; } = new();
}

public class CreateDomainRequest
{
    public CreateDomainRequest()
    {
    }

    public CreateDomainRequest(string domain, string email)
    {
        Domain = domain;
        Email = email;
    }

    [JsonPropertyName("domain")]
    public string Domain { get; set; } = "";
    public string Email { get; set; } = "";
    public string? SenderName { get; set; }
    public string? Region { get; set; }
}

public class UpdateDomainRequest
{
    public string? InboundPrefix { get; set; }
    public string? Email { get; set; }
    public string? SenderName { get; set; }
    public bool? ClickTracking { get; set; }
    public bool? OpenTracking { get; set; }

    [JsonPropertyName("tlsPolicy")]
    public TlsPolicy? TlsPolicy { get; set; }

    [JsonPropertyName("inboundEnabled")]
    public bool? InboundEnabled { get; set; }
}

public class RegionsResponse
{
    public List<string> Items { get; set; } = new();
}

public sealed class ListDomainsParams : PaginatedParams
{
    public bool? Verified { get; set; }
}

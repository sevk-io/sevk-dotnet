using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sevk.Resources;
using Sevk.Types;

namespace Sevk;

public class SevkClient : IDisposable
{
    private static readonly ProductInfoHeaderValue UserAgent = new(
        "sevk-dotnet",
        typeof(SevkClient).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0]);

    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;
    private readonly JsonSerializerOptions _jsonOptions;

    public ContactsResource Contacts { get; }
    public AudiencesResource Audiences { get; }
    public TemplatesResource Templates { get; }
    public BroadcastsResource Broadcasts { get; }
    public DomainsResource Domains { get; }
    public TopicsResource Topics { get; }
    public SegmentsResource Segments { get; }
    public SubscriptionsResource Subscriptions { get; }
    public EmailsResource Emails { get; }
    public WebhooksResource Webhooks { get; }
    public ActivityResource Activity { get; }
    public InboundResource Inbound { get; }
    public OutboundResource Outbound { get; }
    public UsageResource Usage { get; }
    public EventsResource Events { get; }
    public WorkflowsResource Workflows { get; }

    /// <summary>Creates a client for the sevk API.</summary>
    public SevkClient(string apiKey, SevkOptions? options = null)
    {
        var clientOptions = options ?? new SevkOptions();

        _baseUrl = CheckedBaseUrl(clientOptions.BaseUrl).TrimEnd('/') + "/";
        _httpClient = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false
        })
        {
            Timeout = TimeSpan.FromMilliseconds(clientOptions.Timeout)
        };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _httpClient.DefaultRequestHeaders.UserAgent.Add(UserAgent);

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };
        _jsonOptions.Converters.Add(new JsonDataDictionaryConverter(_jsonOptions));

        Contacts = new ContactsResource(this);
        Audiences = new AudiencesResource(this);
        Templates = new TemplatesResource(this);
        Broadcasts = new BroadcastsResource(this);
        Domains = new DomainsResource(this);
        Topics = new TopicsResource(this);
        Segments = new SegmentsResource(this);
        Subscriptions = new SubscriptionsResource(this);
        Emails = new EmailsResource(this);
        Webhooks = new WebhooksResource(this);
        Activity = new ActivityResource(this);
        Inbound = new InboundResource(this);
        Outbound = new OutboundResource(this);
        Usage = new UsageResource(this);
        Events = new EventsResource(this);
        Workflows = new WorkflowsResource(this);
    }

    private string BuildUrl(FormattableString path, string query)
    {
        var values = path.GetArguments()
            .Select(argument => Convert.ToString(argument, CultureInfo.InvariantCulture) ?? "")
            .ToArray();
        if (values.Any(value => value.Length == 0))
        {
            throw new ArgumentException("Path parameter must not be empty");
        }

        var segments = values.Select(value => (object)Uri.EscapeDataString(value)).ToArray();
        var escapedPath = string.Format(CultureInfo.InvariantCulture, path.Format, segments);

        return _baseUrl + escapedPath.TrimStart('/') + query;
    }

    internal Task<T> GetAsync<T>(FormattableString path, CancellationToken cancellationToken) =>
        GetAsync<T>(path, "", cancellationToken);

    internal Task<T> GetAsync<T>(FormattableString path, string query, CancellationToken cancellationToken) =>
        RequestAsync<T>(HttpMethod.Get, BuildUrl(path, query), null, null, cancellationToken);

    internal Task<T> PostAsync<T>(FormattableString path, CancellationToken cancellationToken) =>
        PostAsync<T>(path, null, null, cancellationToken);

    internal Task<T> PostAsync<T>(FormattableString path, object? body, CancellationToken cancellationToken) =>
        PostAsync<T>(path, body, null, cancellationToken);

    internal Task<T> PostAsync<T>(FormattableString path, object? body, IDictionary<string, string>? headers, CancellationToken cancellationToken) =>
        RequestAsync<T>(HttpMethod.Post, BuildUrl(path, ""), body, headers, cancellationToken);

    internal Task<T> PutAsync<T>(FormattableString path, object body, CancellationToken cancellationToken) =>
        RequestAsync<T>(HttpMethod.Put, BuildUrl(path, ""), body, null, cancellationToken);

    internal Task<T> DeleteAsync<T>(FormattableString path, CancellationToken cancellationToken) =>
        RequestAsync<T>(HttpMethod.Delete, BuildUrl(path, ""), null, null, cancellationToken);

    private async Task<T> RequestAsync<T>(
        HttpMethod method,
        string url,
        object? body,
        IDictionary<string, string>? headers,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, url);
        if (body != null || method == HttpMethod.Put)
            request.Content = new StringContent(SerializeBody(body), Encoding.UTF8, "application/json");

        if (headers != null)
        {
            foreach (var header in headers)
                request.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        using var response = await SendAsync(request, cancellationToken);

        return await HandleResponse<T>(response, cancellationToken);
    }

    private string SerializeBody(object? body)
    {
        try
        {
            return JsonSerializer.Serialize(body, _jsonOptions);
        }
        catch (Exception error) when (error is JsonException or ArgumentException or NotSupportedException)
        {
            throw new SevkException("Request body must be JSON serializable", code: "SERIALIZATION_ERROR", innerException: error);
        }
    }

    private static string CheckedBaseUrl(string? baseUrl)
    {
        if (baseUrl == null
            || baseUrl.Any(character => char.IsWhiteSpace(character) || character == '?' || character == '#')
            || !Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || string.IsNullOrEmpty(uri.Host)
            || uri.UserInfo.Length > 0)
        {
            throw new ArgumentException("Base URL must be an absolute http or https URL", "options");
        }

        return baseUrl;
    }

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        try
        {
            return await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (OperationCanceledException error) when (!cancellationToken.IsCancellationRequested)
        {
            throw new SevkException(error.Message, code: error.InnerException is TimeoutException ? "TIMEOUT" : "REQUEST_CANCELLED", innerException: error);
        }
        catch (HttpRequestException error)
        {
            throw new SevkException(error.Message, code: "NETWORK_ERROR", innerException: error);
        }
    }

    private async Task<T> HandleResponse<T>(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw BuildError((int)response.StatusCode, response.Headers, content);
        }

        if (string.IsNullOrWhiteSpace(content))
            throw new SevkException(
                "Expected a JSON response body but received an empty response",
                (int)response.StatusCode,
                "INVALID_RESPONSE",
                responseBody: content
            );

        try
        {
            var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);
            if (result is null)
                throw InvalidResponse((int)response.StatusCode, content);
            return result;
        }
        catch (JsonException)
        {
            throw InvalidResponse((int)response.StatusCode, content);
        }
    }

    private static SevkException InvalidResponse(int status, string content) => new(
        "Expected a JSON response body but received empty or malformed JSON",
        status,
        "INVALID_RESPONSE",
        responseBody: content
    );

    internal static SevkException BuildError(int status, HttpResponseHeaders headers, string content)
    {
        var message = string.IsNullOrEmpty(content) ? $"HTTP {status}" : content;
        var code = "UNKNOWN_ERROR";
        IReadOnlyDictionary<string, IReadOnlyList<string>>? fields = null;
        JsonElement? details = null;
        try
        {
            using var doc = JsonDocument.Parse(content);
            var root = doc.RootElement;

            if (root.ValueKind == JsonValueKind.Object)
            {
                if (root.TryGetProperty("message", out var m) && m.ValueKind == JsonValueKind.String)
                    message = m.GetString() ?? message;

                if (root.TryGetProperty("code", out var c) && c.ValueKind == JsonValueKind.String)
                    code = c.GetString() ?? code;

                if (root.TryGetProperty("details", out var d))
                    details = d.Clone();
                fields = ParseFields(root);
            }
        }
        catch (JsonException)
        {
        }

        int? retryAfter = null;

        if (headers?.RetryAfter?.Delta is { } delta &&
            delta.TotalSeconds is >= 0 and <= int.MaxValue)
            retryAfter = (int)delta.TotalSeconds;

        return new SevkException(message, status, code, fields, retryAfter, content, details);
    }

    private static IReadOnlyDictionary<string, IReadOnlyList<string>> ParseFields(JsonElement root)
    {
        var result = new Dictionary<string, IReadOnlyList<string>>();

        if (!root.TryGetProperty("fields", out var f) || f.ValueKind != JsonValueKind.Object)
            return result;

        foreach (var prop in f.EnumerateObject())
        {
            var list = new List<string>();

            if (prop.Value.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in prop.Value.EnumerateArray())
                    list.Add(item.ValueKind == JsonValueKind.String ? item.GetString() ?? "" : item.GetRawText());
            }
            else
            {
                list.Add(prop.Value.ValueKind == JsonValueKind.String ? prop.Value.GetString() ?? "" : prop.Value.GetRawText());
            }
            result[prop.Name] = list;
        }

        return result;
    }

    /// <summary>Closes the connections the client holds.</summary>
    public void Dispose()
    {
        _httpClient.Dispose();
    }
}

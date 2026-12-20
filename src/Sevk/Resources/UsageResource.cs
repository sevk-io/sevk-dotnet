using Sevk.Types;

namespace Sevk.Resources;

public class UsageResource
{
    private readonly SevkClient _client;

    public UsageResource(SevkClient client) => _client = client;

    /// <summary>Gets the usage and limits of the project.</summary>
    public async Task<ProjectUsage> GetAsync(CancellationToken cancellationToken = default) =>
        await _client.GetAsync<ProjectUsage>($"/usage", cancellationToken);
}

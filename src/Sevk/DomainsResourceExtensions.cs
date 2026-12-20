using Sevk.Resources;
using Sevk.Types;

namespace Sevk;

public static class DomainsResourceExtensions
{
    /// <summary>Lists domains.</summary>
    public static Task<DomainsResponse> ListAsync(this DomainsResource domains, bool verified, CancellationToken cancellationToken = default) =>
        domains.ListAsync(new ListDomainsParams { Verified = verified }, cancellationToken);
}

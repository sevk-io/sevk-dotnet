namespace Sevk.Resources;

internal static class IdempotencyHeaders
{
    public static IDictionary<string, string>? For(string? key) =>
        key == null ? null : new Dictionary<string, string> { { "Idempotency-Key", key } };
}

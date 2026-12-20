namespace Sevk.Types;

public class EventIdentity
{
    private EventIdentity(string? contactId = null, string? email = null, string? externalId = null)
    {
        ContactId = contactId;
        Email = email;
        ExternalId = externalId;
    }

    internal string? ContactId { get; }
    internal string? Email { get; }
    internal string? ExternalId { get; }

    /// <summary>Identifies the contact by id.</summary>
    public static EventIdentity ByContactId(string contactId) => new(contactId: contactId);

    /// <summary>Identifies the contact by email.</summary>
    public static EventIdentity ByEmail(string email, string? externalId = null) =>
        new(email: email, externalId: externalId);

    /// <summary>Identifies the contact by external id.</summary>
    public static EventIdentity ByExternalId(string externalId) => new(externalId: externalId);
}

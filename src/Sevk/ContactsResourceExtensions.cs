using Sevk.Resources;
using Sevk.Types;

namespace Sevk;

public static class ContactsResourceExtensions
{
    /// <summary>Creates a contact.</summary>
    public static Task<Contact> CreateAsync(this ContactsResource contacts, string email, CancellationToken cancellationToken = default) =>
        contacts.CreateAsync(new CreateContactRequest(email), cancellationToken);

    /// <summary>Updates many contacts in one request, matched by email.</summary>
    public static Task<ContactBatchResponse> UpdateBatchAsync(this ContactsResource contacts, List<UpdateContactBatchEntry> entries, bool? triggerWorkflows = null, CancellationToken cancellationToken = default) =>
        contacts.UpdateBatchAsync(new UpdateContactBatchRequest(entries) { TriggerWorkflows = triggerWorkflows }, cancellationToken);
}

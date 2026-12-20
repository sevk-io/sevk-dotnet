using Sevk.Types;
using Sevk.Markup;

namespace Sevk.Resources;

public class EmailsResource
{
    private readonly SevkClient _client;

    public EmailsResource(SevkClient client) => _client = client;

    /// <summary>Sends an email.</summary>
    public async Task<SendEmailResponse> SendAsync(SendEmailRequest request, SendOptions? options = null, CancellationToken cancellationToken = default)
    {
        var wire = WithRenderedContent(new SendEmailRequest(request.From, request.To, request.Subject) { ScheduledAt = request.ScheduledAt }, request);

        return await _client.PostAsync<SendEmailResponse>($"/emails", wire, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);
    }

    /// <summary>Sends up to 100 emails in one request.</summary>
    public async Task<SendBatchResponse> SendBatchAsync(SendEmailBatchRequest request, SendOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (request.Emails == null)
        {
            return await _client.PostAsync<SendBatchResponse>($"/emails/batch", request, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);
        }

        var wire = new SendEmailBatchRequest(new List<SendEmailBatchItem>());

        for (var index = 0; index < request.Emails.Count; index++)
        {
            var email = request.Emails[index];
            if (email == null)
            {
                wire.Emails.Add(null!);
                continue;
            }

            wire.Emails.Add(WithRenderedContent(new SendEmailBatchItem(email.From, email.To, email.Subject), email));
        }

        return await _client.PostAsync<SendBatchResponse>($"/emails/batch", wire, IdempotencyHeaders.For(options?.IdempotencyKey), cancellationToken);
    }

    private static T WithRenderedContent<T>(T wire, EmailContent source) where T : EmailContent
    {
        wire.Html = !string.IsNullOrEmpty(source.Markup) ? Renderer.Render(source.Markup) : source.Html;
        wire.Text = source.Text;
        wire.ReplyTo = source.ReplyTo;
        wire.Cc = source.Cc;
        wire.Bcc = source.Bcc;
        wire.Attachments = source.Attachments;
        wire.OpenTracking = source.OpenTracking;
        wire.ClickTracking = source.ClickTracking;
        wire.Headers = source.Headers;

        return wire;
    }

    /// <summary>Gets an email.</summary>
    public async Task<Email> GetAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.GetAsync<Email>($"/emails/{id}", cancellationToken);

    /// <summary>Reschedules a scheduled email.</summary>
    public async Task<Email> UpdateAsync(string id, UpdateScheduledEmailRequest request, CancellationToken cancellationToken = default) =>
        await _client.PutAsync<Email>($"/emails/{id}", request, cancellationToken);

    /// <summary>Cancels a scheduled email.</summary>
    public async Task<Email> CancelAsync(string id, CancellationToken cancellationToken = default) =>
        await _client.PostAsync<Email>($"/emails/{id}/cancel", cancellationToken);
}

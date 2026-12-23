using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;

namespace ComplaintTriage;

public sealed class Worker(
    ILogger<Worker> logger,
    IConfiguration config,
    AuditRepository audit,
    ComplaintClassifier classifier) : BackgroundService
{
    private readonly string? _user = Environment.GetEnvironmentVariable("TRIAGE_MAIL_USER");
    private readonly string? _password = Environment.GetEnvironmentVariable("TRIAGE_MAIL_PASSWORD");
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(config.GetValue("Triage:PollSeconds", 45));

    protected override async Task ExecuteAsync(CancellationToken ct)
    {
        if (string.IsNullOrEmpty(_user) || string.IsNullOrEmpty(_password))
            throw new InvalidOperationException(
                "TRIAGE_MAIL_USER / TRIAGE_MAIL_PASSWORD environment variables are not set.");

        logger.LogInformation("Complaint triage started. Polling every {Seconds}s.", _interval.TotalSeconds);

        while (!ct.IsCancellationRequested)
        {
            try
            {
                await PollOnceAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Poll failed; will retry next cycle.");
            }

            try { await Task.Delay(_interval, ct); }
            catch (OperationCanceledException) { break; }
        }

        logger.LogInformation("Complaint triage stopped.");
    }

    private async Task PollOnceAsync(CancellationToken ct)
    {
        using var client = new ImapClient();
        await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect, ct);
        await client.AuthenticateAsync(_user!, _password!, ct);

        var inbox = client.Inbox;
        await inbox.OpenAsync(FolderAccess.ReadWrite, ct);

        var uids = await inbox.SearchAsync(SearchQuery.NotSeen, ct);
        if (uids.Count > 0)
            logger.LogInformation("Found {Count} unread email(s).", uids.Count);

        foreach (var uid in uids)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                await HandleAsync(inbox, uid, ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Left unread, so it is retried next cycle.
                logger.LogError(ex, "Could not process email UID {Uid}.", uid);
            }
        }

        await client.DisconnectAsync(true, ct);
    }

    private async Task HandleAsync(IMailFolder inbox, UniqueId uid, CancellationToken ct)
    {
        var msg = await inbox.GetMessageAsync(uid, ct);

        var messageId = string.IsNullOrWhiteSpace(msg.MessageId)
            ? $"nomsgid-{inbox.UidValidity}-{uid.Id}"
            : msg.MessageId;

        if (await audit.ExistsAsync(messageId, ct))
        {
            await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true, ct);
            logger.LogInformation("Skipped (already processed): {MessageId}", messageId);
            return;
        }

        var from = msg.From.Mailboxes.FirstOrDefault()?.Address ?? msg.From.ToString();
        var subject = msg.Subject ?? "";
        var body = msg.TextBody ?? "";

        var outcome = await classifier.ClassifyAsync(from, subject, body, ct);

        var record = new ComplaintRecord(
            MessageId: messageId,
            FromAddress: from,
            Subject: subject,
            BodyText: body,
            ReceivedUtc: msg.Date.UtcDateTime,
            Status: outcome.Result is null ? "HumanReview" : "Processed",
            Category: outcome.Result?.Category,
            Urgency: outcome.Result?.Urgency,
            Summary: outcome.Result?.Summary,
            Attempts: outcome.Attempts,
            ErrorDetail: outcome.Error,
            ModelId: ComplaintClassifier.ModelId);

        var inserted = await audit.TryInsertAsync(record, ct);
        await inbox.AddFlagsAsync(uid, MessageFlags.Seen, true, ct);

        logger.LogInformation(
            "{Status}: \"{Subject}\" -> {Category}/{Urgency} (inserted: {Inserted})",
            record.Status, subject, record.Category ?? "-", record.Urgency ?? "-", inserted);
    }
}
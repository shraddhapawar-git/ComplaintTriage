using ComplaintTriage;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddSingleton<AuditRepository>();

var host = builder.Build();
host.Run();

/*
//Test Email Read
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;

var user = Environment.GetEnvironmentVariable("TRIAGE_MAIL_USER");
var pass = Environment.GetEnvironmentVariable("TRIAGE_MAIL_PASSWORD");
if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
{
    Console.WriteLine("Missing environment variables.");
    return;
}

using var client = new ImapClient();
await client.ConnectAsync("imap.gmail.com", 993, SecureSocketOptions.SslOnConnect);
await client.AuthenticateAsync(user, pass);

var inbox = client.Inbox;
await inbox.OpenAsync(FolderAccess.ReadOnly);

var uids = await inbox.SearchAsync(SearchQuery.NotSeen);
Console.WriteLine($"Unread: {uids.Count}");

foreach (var uid in uids)
{
    var msg = await inbox.GetMessageAsync(uid);
    Console.WriteLine($"{uid} | {msg.MessageId} | {msg.From} | {msg.Subject}");
}

await client.DisconnectAsync(true);
*/
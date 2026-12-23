# Complaint Triage Service

A small demo that reads customer complaint emails from a mailbox, asks Claude to classify each one, and keeps a full audit log in SQL Server.

> Demo project. It uses a dummy Gmail account and synthetic emails only.

## Architecture

```mermaid
flowchart LR
    A[Dummy Gmail inbox] -->|IMAP poll, every 45s| B[.NET Worker Service]
    B -->|already processed?| D[(SQL Server audit log)]
    B -->|email text| C[Claude Haiku 5.5]
    C -->|JSON: category, urgency, summary| B
    B -->|every result, incl. HumanReview| D
```

## How it works

1. A `BackgroundService` polls the mailbox over IMAP (MailKit) and picks up unread emails.
2. Each email's `Message-ID` is checked against the audit table. Known emails are skipped.
3. New emails go to Claude with a prompt that returns JSON: `category`, `urgency`, `summary` (max 12 words).
4. The code validates the JSON. If it is invalid, it retries once.
5. If it is still invalid, the email is saved with status `HumanReview` instead of being lost.
6. The result is written to the audit table first, then the email is marked as read.

## Design decisions

- **Never processed twice:** a unique constraint on `MessageId` in SQL Server enforces this, as well as the code check. The row is saved before the email is marked read, so a crash cannot cause a duplicate.
- **Safe fallback:** a bad model reply goes to a human review queue and never blocks other emails.
- **Prompt injection:** the email text is passed as data inside tags, and the prompt says not to follow instructions in it. One test case checks this.
- **No secrets in the repo:** the mailbox user, app password and Claude API key come from environment variables.

## Setup

1. Install the .NET SDK 10, SQL Server, and enable IMAP on a dummy Gmail account with an app password.
2. Run `sql/001_create_audit.sql` to create the database and table.
3. Set environment variables: `ANTHROPIC_API_KEY`, `TRIAGE_MAIL_USER`, `TRIAGE_MAIL_PASSWORD`.
4. Check the connection string in `appsettings.json`.
5. Run `dotnet run`.

## Accuracy test

20 labelled synthetic complaints in `eval/cases.json`. Run it with:

```
dotnet run -- --eval
```

Latest result (full table in `eval/results.md`):

| Measure | Result |
|---|---|
| Category accuracy | 20/20 (100%) |
| Urgency accuracy | 19/20 (95%) |
| Sent to human review | 0 |

The one urgency miss was a refund overdue by 30 days, labelled Medium and classified High. Urgency is partly a judgement call. The first test run also exposed truncated replies caused by a too-small token limit, which was fixed.

## Known limitations

- 20 cases is a small sample, written by the author.
- Only the plain-text part of an email is read. HTML-only emails arrive with an empty body.
- Polling, not push. Expect up to about 45 seconds of delay.
- Designed for one running instance.
- A transitive dependency was flagged (NU1903) and pinned to a newer version.
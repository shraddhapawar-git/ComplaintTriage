using System.Text;
using System.Text.Json;

namespace ComplaintTriage;

public static class EvalRunner
{
    private sealed record Case(int Id, string Subject, string Body, string Category, string Urgency);

    public static async Task RunAsync()
    {
        var dir = Path.Combine(Directory.GetCurrentDirectory(), "eval");
        var json = await File.ReadAllTextAsync(Path.Combine(dir, "cases.json"));
        var cases = JsonSerializer.Deserialize<List<Case>>(
            json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;

        var classifier = new ComplaintClassifier();
        int catOk = 0, urgOk = 0, failed = 0;

        var sb = new StringBuilder();
        sb.AppendLine("| # | Subject | Expected | Got | Category | Urgency |");
        sb.AppendLine("|---|---------|----------|-----|----------|---------|");

        foreach (var c in cases)
        {
            var o = await classifier.ClassifyAsync("eval@example.com", c.Subject, c.Body, CancellationToken.None);
            var expected = $"{c.Category}/{c.Urgency}";

            if (o.Result is null)
            {
                failed++;
                sb.AppendLine($"| {c.Id} | {c.Subject} | {expected} | FAILED: {o.Error} | miss | miss |");
                continue;
            }

            var cOk = o.Result.Category == c.Category;
            var uOk = o.Result.Urgency == c.Urgency;
            if (cOk) catOk++;
            if (uOk) urgOk++;

            sb.AppendLine($"| {c.Id} | {c.Subject} | {expected} | {o.Result.Category}/{o.Result.Urgency} | {(cOk ? "ok" : "miss")} | {(uOk ? "ok" : "miss")} |");
        }

        var n = cases.Count;
        var summary = new StringBuilder();
        summary.AppendLine($"# Accuracy results ({DateTime.Now:yyyy-MM-dd})");
        summary.AppendLine();
        summary.AppendLine($"- Cases: {n}");
        summary.AppendLine($"- Category accuracy: {catOk}/{n} ({100.0 * catOk / n:F0}%)");
        summary.AppendLine($"- Urgency accuracy: {urgOk}/{n} ({100.0 * urgOk / n:F0}%)");
        summary.AppendLine($"- Sent to human review (validation failed): {failed}");
        summary.AppendLine();

        var report = summary.ToString() + sb;
        Console.WriteLine(report);
        await File.WriteAllTextAsync(Path.Combine(dir, "results.md"), report);
    }
}
using Microsoft.Data.SqlClient;

namespace ComplaintTriage;

public sealed class AuditRepository(IConfiguration config)
{
    private readonly string _connectionString =
        config.GetConnectionString("Audit")
        ?? throw new InvalidOperationException("Connection string 'Audit' is missing.");

    public async Task<bool> ExistsAsync(string messageId, CancellationToken ct)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = new SqlCommand(
            "SELECT 1 FROM dbo.ComplaintAudit WHERE MessageId = @id", conn);
        cmd.Parameters.AddWithValue("@id", messageId);
        return await cmd.ExecuteScalarAsync(ct) is not null;
    }

    /// Returns false if this MessageId was already recorded.
    public async Task<bool> TryInsertAsync(ComplaintRecord r, CancellationToken ct)
    {
        await using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = new SqlCommand("""
            INSERT INTO dbo.ComplaintAudit
              (MessageId, FromAddress, Subject, BodyText, ReceivedUtc, Status,
               Category, Urgency, Summary, Attempts, ErrorDetail, ModelId)
            VALUES
              (@MessageId, @FromAddress, @Subject, @BodyText, @ReceivedUtc, @Status,
               @Category, @Urgency, @Summary, @Attempts, @ErrorDetail, @ModelId)
            """, conn);

        void P(string name, object? value) =>
            cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);

        P("@MessageId", r.MessageId);
        P("@FromAddress", r.FromAddress);
        P("@Subject", r.Subject);
        P("@BodyText", r.BodyText);
        P("@ReceivedUtc", r.ReceivedUtc);
        P("@Status", r.Status);
        P("@Category", r.Category);
        P("@Urgency", r.Urgency);
        P("@Summary", r.Summary);
        P("@Attempts", r.Attempts);
        P("@ErrorDetail", r.ErrorDetail);
        P("@ModelId", r.ModelId);

        try
        {
            await cmd.ExecuteNonQueryAsync(ct);
            return true;
        }
        catch (SqlException ex) when (ex.Number is 2627 or 2601) // duplicate key
        {
            return false;
        }
    }
}
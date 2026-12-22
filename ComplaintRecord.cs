namespace ComplaintTriage;

public sealed record ComplaintRecord(
    string MessageId,
    string? FromAddress,
    string? Subject,
    string? BodyText,
    DateTime? ReceivedUtc,
    string Status,          // "Processed" or "HumanReview"
    string? Category,
    string? Urgency,
    string? Summary,
    int Attempts,
    string? ErrorDetail,
    string? ModelId);
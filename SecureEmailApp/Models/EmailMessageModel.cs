namespace SecureEmailApp.Models;

public sealed record EmailMessageModel
{
    public uint? ImapUid { get; init; }
    public string From { get; init; } = "";
    public string To { get; init; } = "";
    public string Subject { get; init; } = "";
    public DateTimeOffset Date { get; init; }
    public string BodyText { get; init; } = "";
}

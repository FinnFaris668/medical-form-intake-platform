namespace FormIntake.Domain.Entities;

public sealed class FormJob
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string FormType { get; set; } = "Form_A";
    public string FileName { get; set; } = "";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public string Provider { get; set; } = "Local";
    public double Confidence { get; set; }
    public Dictionary<string, string> Fields { get; set; } = new();
    public string? PaymentId { get; set; }
    public string PaymentStatus { get; set; } = "not_started";
}

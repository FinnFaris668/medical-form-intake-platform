using System.Collections.Concurrent;
using FormIntake.Application.Abstractions;
using FormIntake.Domain.Entities;

namespace FormIntake.Infrastructure.Forms;

public sealed class FormIntakeService
{
    private readonly IAzureAiClient _ai;
    private readonly IPaymentGateway _payments;
    private readonly ConcurrentDictionary<Guid, FormJob> _jobs = new();

    public FormIntakeService(IAzureAiClient ai, IPaymentGateway payments)
    {
        _ai = ai; _payments = payments;
    }

    public IReadOnlyList<FormJob> List() => _jobs.Values.OrderByDescending(j => j.CreatedAt).ToList();
    public FormJob? Get(Guid id) => _jobs.TryGetValue(id, out var j) ? j : null;

    public async Task<FormJob> ProcessAsync(string formType, string fileName, string payload, CancellationToken ct = default)
    {
        var extraction = await _ai.ExtractFormAsync(formType, payload, ct);
        var job = new FormJob
        {
            FormType = formType,
            FileName = string.IsNullOrWhiteSpace(fileName) ? "upload.png" : fileName,
            Provider = extraction.Provider,
            Confidence = extraction.Confidence,
            Fields = new Dictionary<string, string>(extraction.Fields)
        };
        _jobs[job.Id] = job;
        return job;
    }

    public async Task<object> ChargeProcessingFeeAsync(Guid jobId, CancellationToken ct = default)
    {
        var job = Get(jobId) ?? throw new InvalidOperationException("Job not found.");
        var intent = await _payments.CreatePaymentIntentAsync(1500, "usd", $"Form processing {job.FormType}", ct);
        job.PaymentId = intent.PaymentId;
        job.PaymentStatus = intent.Status;
        return new { job.Id, payment = intent };
    }

    public async Task<FormJob> ConfirmAsync(Guid jobId, CancellationToken ct = default)
    {
        var job = Get(jobId) ?? throw new InvalidOperationException("Job not found.");
        if (string.IsNullOrWhiteSpace(job.PaymentId)) throw new InvalidOperationException("No payment.");
        var confirmed = await _payments.ConfirmTestPaymentAsync(job.PaymentId, ct);
        job.PaymentStatus = confirmed.Status;
        return job;
    }
}

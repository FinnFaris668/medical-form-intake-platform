using Microsoft.AspNetCore.Mvc;
using FormIntake.Infrastructure.Forms;

namespace FormIntake.Api.Controllers;

[ApiController]
[Route("api/forms")]
public sealed class FormsController : ControllerBase
{
    private readonly FormIntakeService _svc;
    public FormsController(FormIntakeService svc) => _svc = svc;

    [HttpGet] public IActionResult List() => Ok(_svc.List());
    [HttpGet("{id:guid}")] public IActionResult Get(Guid id) => _svc.Get(id) is { } j ? Ok(j) : NotFound();

    public sealed record ProcessRequest(string FormType, string FileName, string Payload);
    [HttpPost("process")]
    public async Task<IActionResult> Process([FromBody] ProcessRequest req, CancellationToken ct)
        => Ok(await _svc.ProcessAsync(req.FormType, req.FileName, req.Payload, ct));

    [HttpPost("{id:guid}/charge")]
    public async Task<IActionResult> Charge(Guid id, CancellationToken ct) => Ok(await _svc.ChargeProcessingFeeAsync(id, ct));

    [HttpPost("{id:guid}/confirm-payment")]
    public async Task<IActionResult> Confirm(Guid id, CancellationToken ct) => Ok(await _svc.ConfirmAsync(id, ct));
}

using Xunit;
using FormIntake.Infrastructure.AzureAi;
using FormIntake.Infrastructure.Forms;
using FormIntake.Infrastructure.Payments;

namespace FormIntake.UnitTests;

public class FormIntakeTests
{
    [Fact]
    public async Task Process_Extracts_Fields()
    {
        var svc = new FormIntakeService(new LocalAzureAiClient(), new MockPaymentGateway());
        var job = await svc.ProcessAsync("Form_A", "clinic.png", "patient: Jamie Lee; clinic: Eastside");
        Assert.Equal("Form_A", job.FormType);
        Assert.True(job.Fields.ContainsKey("PatientName"));
        Assert.Equal("Jamie Lee", job.Fields["PatientName"]);
    }
}

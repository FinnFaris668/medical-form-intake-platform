using FormIntake.Application.Abstractions;
using FormIntake.Infrastructure.AzureAi;
using FormIntake.Infrastructure.Options;
using FormIntake.Infrastructure.Payments;
using FormIntake.Infrastructure.Workday;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FormIntake.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<WorkdayOptions>(configuration.GetSection(WorkdayOptions.SectionName));
        services.Configure<AzureAiOptions>(configuration.GetSection(AzureAiOptions.SectionName));
        services.Configure<PaymentsOptions>(configuration.GetSection(PaymentsOptions.SectionName));

        services.AddSingleton<IWorkdayClient, MockWorkdayClient>();
        services.AddSingleton<IAzureAiClient, LocalAzureAiClient>();
        services.AddSingleton<IPaymentGateway>(sp =>
                {
                    var opts = configuration.GetSection(PaymentsOptions.SectionName).Get<PaymentsOptions>() ?? new PaymentsOptions();
                    if (string.Equals(opts.Mode, "StripeTest", StringComparison.OrdinalIgnoreCase))
                    {
                        return new StripeTestPaymentGateway(Microsoft.Extensions.Options.Options.Create(opts));
                    }
                    return new MockPaymentGateway();
                });

services.AddSingleton<FormIntake.Infrastructure.Forms.FormIntakeService>();
        return services;
    }
}

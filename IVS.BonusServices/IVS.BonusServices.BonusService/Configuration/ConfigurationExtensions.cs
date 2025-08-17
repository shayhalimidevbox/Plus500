using IVS.Infrastructure.Tracing.Config;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Configuration;

public static class ConfigurationExtensions
{
    public static void AddConfigurationOptions(this WebApplicationBuilder builder)
    {
        builder.Services.AddOptions<BonusServiceConfiguration>()
            .Bind(builder.Configuration.GetSection(BonusServiceConfiguration.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddOptions<ServiceIdentityOptions>()
            .Bind(builder.Configuration.GetSection(ServiceIdentityOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddOptions<FuturesServiceConfigurationOptions>()
            .Bind(builder.Configuration.GetSection(FuturesServiceConfigurationOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddOptions<CashierServiceConfigurationOptions>()
            .Bind(builder.Configuration.GetSection(CashierServiceConfigurationOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddOptions<TracingSamplingOptions>()
            .Bind(builder.Configuration.GetSection($"bonus:service:tracing-sampling"))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        builder.Services.AddSingleton<IConfigureOptions<TracingOptions>, IvsTracingOptionsConfigurator>();
    }
}
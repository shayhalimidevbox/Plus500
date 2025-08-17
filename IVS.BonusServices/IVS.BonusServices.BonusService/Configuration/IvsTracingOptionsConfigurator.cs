using IVS.Infrastructure.Tracing.Config;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Configuration;

public class IvsTracingOptionsConfigurator : IConfigureOptions<TracingOptions>
{
    private readonly IOptions<ServiceIdentityOptions> _serviceIdentityOptionsAccessor;
    private readonly IHostEnvironment _hostEnvironment;

    public IvsTracingOptionsConfigurator(IOptions<ServiceIdentityOptions> serviceIdentityOptionsAccessor, IHostEnvironment hostEnvironment)
    {
        _serviceIdentityOptionsAccessor = serviceIdentityOptionsAccessor;
        _hostEnvironment = hostEnvironment;
    }

    public void Configure(TracingOptions options)
    {
        options.IdentityName = _serviceIdentityOptionsAccessor.Value.IdentityName;
        options.IdentityNamespace = BonusServiceConfiguration.SERVICE_NAME;
        options.Version = _serviceIdentityOptionsAccessor.Value.Version ?? "NA";

        //Enable console exporter for development environment
        options.EnableConsoleExporter = _hostEnvironment.IsDevelopment();
    }
}
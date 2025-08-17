using System.Text.Json;
using IVS.BonusServices.BonusService.Configuration;
using IVS.Logging;
using Microsoft.Extensions.Options;

namespace IVS.BonusServices.BonusService.Extensions;

public static class LoggerExtensions
{
    private static readonly JsonSerializerOptions SerializerOptions;
    static LoggerExtensions()
    {
        SerializerOptions = new JsonSerializerOptions();
    }
    public static void ConfigureCommonLogging(this IHostBuilder host)
    {
        //according to: https://stackoverflow.com/questions/64109799/log4neterror-could-not-create-appender-console-of-type-log4net-appender-colo
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        host.ConfigureLogging((context, builder) =>
        {
            var serviceProvider = builder.Services.BuildServiceProvider();
            var serviceIdentityOptionsAccessor = serviceProvider.GetRequiredService<IOptions<ServiceIdentityOptions>>();
            builder.ClearProviders();
            AddLog4NetConfiguration(context, builder, serviceIdentityOptionsAccessor.Value);

            var loggingSection = context.Configuration.GetSection("Logging");
            builder.AddConfiguration(loggingSection);
            builder.Configure(options =>
            {
                options.ActivityTrackingOptions = ActivityTrackingOptions.SpanId
                                                  | ActivityTrackingOptions.TraceId;
            });
        });
    }

    private static void AddLog4NetConfiguration(HostBuilderContext hostBuilderContext, ILoggingBuilder loggingBuilder, ServiceIdentityOptions serviceIdentityOptions)
    {
        var loggerIdentifier = serviceIdentityOptions.ServiceIdentity;
        var environmentName = hostBuilderContext.HostingEnvironment.EnvironmentName;

        var perEnvLog4NetConfig = Path.Combine(AppContext.BaseDirectory, $"log4net.{environmentName}.config");
        if (File.Exists(perEnvLog4NetConfig))
        {
            AddXLogger(loggingBuilder, perEnvLog4NetConfig, loggerIdentifier, includeScopes: true);
            return;
        }

        var log4NetConfigPath = Path.Combine(AppContext.BaseDirectory, "log4net.config");
        AddXLogger(loggingBuilder, log4NetConfigPath, loggerIdentifier, includeScopes: true);
    }

    private static void AddXLogger(ILoggingBuilder loggingBuilder, string configFile, string loggerIdentifier, bool includeScopes)
        => loggingBuilder.AddProvider(new XLoggerProvider(configFile, loggerIdentifier, includeScopes));

    public static string DumpObject(this object? dumpObject)
    {
        if (dumpObject == null)
        {
            return "null";
        }
        try
        {
            return dumpObject.GetType().Name + " :: " + JsonSerializer.Serialize(dumpObject, options: SerializerOptions);
        }
        catch (Exception)
        {
            return "dump object failed";
        }
    }
}
using IVS.BonusServices.IvsMediator.Client.ClientApi;
using System.Text.Json.Serialization;
using IVS.BonusServices.BonusService;
using IVS.BonusServices.BonusService.Configuration;
using IVS.BonusServices.BonusService.Repositories;
using IVS.BonusServices.BonusService.ScheduledTasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using IVS.BonusServices.BonusService.Extensions;
using IVS.Infrastructure.ConfigStore.Consul;
using IVS.Infrastructure.ConfigStore.Options;
using Microsoft.Extensions.FileProviders;
using IVS.Infrastructure.ServiceDiscovery.Integration.NetAspCore;
using IVS.Infrastructure.Tracing.Net;

var builder = WebApplication.CreateBuilder(args);

// Add Web.config support
var webConfigPath = Path.Combine(AppContext.BaseDirectory, "web.config");
builder.Configuration.AddXmlFile(webConfigPath, optional: false, reloadOnChange: true);
builder.Host.ConfigureCommonLogging();
// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddServiceDiscovery();
builder.Services.AddIvsMediatorServiceClient();
builder.AddConfigStore(options =>
{
    options.UseConfigProvider = true;
    options.ConfigProviderOptions = new ConfigProviderOptions
    {
        Collection = BonusServiceConfiguration.SERVICE_CONFIG_STORE_COLLECTION,
        ThrowOnPrefetchFailure = true
    };
});
builder.Services.AddTracing();
builder.AddConfigurationOptions();
builder.Services.AddDbContext<BonusDbContext>((provider, options) =>
{
    var futuresTradingOptionsAccessor = provider.GetRequiredService<IOptions<BonusServiceConfiguration>>();
    options.UseSqlServer(futuresTradingOptionsAccessor.Value.SqlConnectionConfiguration
        .SqlServerConnectionString);
});
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy = null;
        opts.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

builder.Services.AddSwaggerGen(options =>
{
    //fix default value display to enum in api https://github.com/domaindrivendev/Swashbuckle.AspNetCore/issues/1164
    options.UseInlineDefinitionsForEnums();
});
builder.Services.AddServices();
builder.Services.AddRabbit();

if (!builder.Environment.IsDevelopment())
{
    builder.Services.AddScheduledTasks();
}

var app = builder.Build();

app.UseSwagger();
if (!app.Environment.IsProduction())
{
    app.UseSwaggerUI();
}
app.UseFileServer(new FileServerOptions
{
    RequestPath = "",
    StaticFileOptions =
    {
        FileProvider = new PhysicalFileProvider(Path.Combine(builder.Environment.ContentRootPath,"lb-health"))
    },
    EnableDirectoryBrowsing = false
});

app.UseAuthorization();

app.MapControllers();

app.Run();
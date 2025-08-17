using System;
using System.Diagnostics;
using System.Net;
using System.Web;
using IVS.BLL.Common;
using IVS.BLL.Services;
using IVS.Common.Config;
using IVS.Infrastructure.ServiceDiscovery;
using log4net;
using GlobalConfiguration = System.Web.Http.GlobalConfiguration;

namespace IVS.BonusServices.IvsMediator
{
    public class WebApiApplication : HttpApplication
    {
        private static readonly ILog Logger = BLLUtils.GetLogger(nameof(WebApiApplication));

        protected void Application_Start()
        {
            ServiceDiscoveryClient.Instance.Initialize(BllLoggerFactory.Instance, CommonConfig.GetConfig().Environment.ToString());
            BLLUtils.ServiceCommonStart(new ServiceStartRequestParams
            {
                InitBllCache = true,
                InitDBDal = true,
                IsSubscribeToEvents = true,
                InitAppDomainExceptionHandler = false,
                InitLocalization = true,
                ServiceDiscoveryClient = ServiceDiscoveryClient.Instance
            });

            GlobalConfiguration.Configure(WebApiConfig.Register);
            
            ServicesDependencies.Start(GlobalConfiguration.Configuration);
            
            Logger.Info($"******* Started - Identity: '{BLLConfig.GetConfig().IdentityNamespace}.{BLLConfig.GetConfig().IdentityName}', PID:{Process.GetCurrentProcess().Id}, HostName:{Dns.GetHostName()}, Version:{BLLConfig.GetConfig().Version}, CommitID:{BLLConfig.GetConfig().CommitID} *******");
        }
        protected void Application_End(object sender, EventArgs e)
        {
            Logger.Info($"******* Stopping - Identity: '{BLLConfig.GetConfig().IdentityNamespace}.{BLLConfig.GetConfig().IdentityName}' *******");

            ServicesDependencies.Stop();
            BLLUtils.GeneralStop();

            Logger.Info($"******* Stopped - Identity: '{BLLConfig.GetConfig().IdentityNamespace}.{BLLConfig.GetConfig().IdentityName}' *******");
        }
    }
}

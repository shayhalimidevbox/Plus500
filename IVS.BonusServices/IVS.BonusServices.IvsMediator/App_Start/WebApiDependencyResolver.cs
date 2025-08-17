using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Http.Dependencies;
using Microsoft.Extensions.DependencyInjection;

namespace IVS.BonusServices.IvsMediator
{
    public class WebApiDependencyResolver : IDependencyResolver
    {
        private readonly IServiceScope _serviceScope;
        private readonly IServiceProvider _rootServiceProvider;

        public WebApiDependencyResolver(IServiceProvider rootServiceProvider)
        {
            _serviceScope = rootServiceProvider.CreateScope();
            _rootServiceProvider = rootServiceProvider;
        }

        private WebApiDependencyResolver(IServiceScope serviceScope)
        {
            _serviceScope = serviceScope;
        }

        public IDependencyScope BeginScope()
        {
            return new WebApiDependencyResolver(_rootServiceProvider.CreateScope());
        }

        public void Dispose()
        {
            _serviceScope.Dispose();
        }

        public object GetService(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetService(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return _serviceScope.ServiceProvider.GetServices(serviceType);
        }
    }
    public class MvcDependencyResolver : System.Web.Mvc.IDependencyResolver
    {
        private readonly IServiceProvider _provider;
        public MvcDependencyResolver(IServiceProvider provider) => _provider = provider;

        public object GetService(Type serviceType) => GetServiceScope()
            .ServiceProvider.GetService(serviceType);

        public IEnumerable<object> GetServices(Type serviceType) => GetServiceScope()
            .ServiceProvider.GetServices(serviceType);

        private IServiceScope GetServiceScope()
        {
            if (HttpContext.Current == null)
            {
                return _provider.CreateScope();
            }

            if (HttpContext.Current.Items[typeof(IServiceScope)] == null)
            {
                var serviceScope = _provider.CreateScope();
                HttpContext.Current.Items[typeof(IServiceScope)] = serviceScope;
                return serviceScope;
            }

            return (IServiceScope)HttpContext.Current.Items[typeof(IServiceScope)];
        }
    }

}
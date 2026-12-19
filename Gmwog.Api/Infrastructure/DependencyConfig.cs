using Gmwog.Api.Data;
using Gmwog.Api.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Dependencies;

namespace Gmwog.Api.Infrastructure
{
    public static class DependencyConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.DependencyResolver = new SimpleDependencyResolver();
        }
    }

    internal sealed class SimpleDependencyResolver : IDependencyResolver
    {
        private readonly DependencyScope _rootScope = new DependencyScope();

        public IDependencyScope BeginScope()
        {
            return new DependencyScope();
        }

        public object GetService(Type serviceType)
        {
            return _rootScope.GetService(serviceType);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return Enumerable.Empty<object>();
        }

        public void Dispose()
        {
            _rootScope.Dispose();
        }
    }

    internal sealed class DependencyScope : IDependencyScope
    {
        private readonly GmwogDbEntities _dbContext;
        private readonly Dictionary<Type, object> _services;

        public DependencyScope()
        {
            _dbContext = new GmwogDbEntities();
            _services = new Dictionary<Type, object>
            {
                { typeof(AuthService), new AuthService(_dbContext) },
                { typeof(CatalogService), new CatalogService(_dbContext) },
                { typeof(CartService), new CartService(_dbContext) },
                { typeof(FavoritesService), new FavoritesService(_dbContext) },
                { typeof(OrderService), new OrderService(_dbContext) },
                { typeof(AdminService), new AdminService(_dbContext) }
            };
        }

        public object GetService(Type serviceType)
        {
            object service;
            if (_services.TryGetValue(serviceType, out service))
                return service;

            if (serviceType.IsAbstract || serviceType.IsInterface ||
                !typeof(ApiController).IsAssignableFrom(serviceType))
                return null;

            var constructor = serviceType.GetConstructors()
                .OrderByDescending(item => item.GetParameters().Length)
                .FirstOrDefault();
            if (constructor == null)
                return null;

            var arguments = constructor.GetParameters()
                .Select(parameter => GetService(parameter.ParameterType))
                .ToArray();
            if (arguments.Any(argument => argument == null))
                return null;

            return Activator.CreateInstance(serviceType, arguments);
        }

        public IEnumerable<object> GetServices(Type serviceType)
        {
            return Enumerable.Empty<object>();
        }

        public void Dispose()
        {
            _dbContext.Dispose();
        }
    }
}

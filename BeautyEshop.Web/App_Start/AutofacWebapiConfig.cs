using Autofac;
using Autofac.Integration.Mvc;
using Autofac.Integration.WebApi;
using BeautyEshop.Models;
using Service.IService;
using Service.Service;
using Services.IService;
using Services.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace BeautyEshop.Web
{
    public static class AutofacWebapiConfig
    {
        public static IContainer Container;

        

        public static void Initialize(HttpConfiguration config)
        {
            var container = RegisterServices(new ContainerBuilder());
            DependencyResolver.SetResolver(new AutofacDependencyResolver(container)); // For MVC
            // برای Web API
            config.DependencyResolver = new AutofacWebApiDependencyResolver(container);
        }



        private static IContainer RegisterServices(ContainerBuilder builder)
        {
            var config = GlobalConfiguration.Configuration;

            builder.RegisterControllers(Assembly.GetExecutingAssembly());
            builder.RegisterApiControllers(Assembly.GetExecutingAssembly());
            builder.RegisterFilterProvider();
            builder.RegisterWebApiFilterProvider(config);
           
            builder.RegisterType<DatabaseContext>().AsSelf();
            builder.RegisterType<ServiceCollections>().AsSelf();
            builder.RegisterType<ProductService>().As<IProductService>();
            builder.RegisterGeneric(typeof(BaseService<>)).As(typeof(IBaseService<>)).InstancePerRequest();

            // Finally, build the container
            var container = builder.Build();
            return container;
        }


    }
}
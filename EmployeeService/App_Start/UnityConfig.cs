using AutoMapper;
using EmployeeService.App_Start;
using EmployeeService.Data;
using EmployeeService.Repositories;
using EmployeeService.Services;
using System.Configuration;
using System.Web.Http;
using Unity;
using Unity.WebApi;

namespace EmployeeService
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();
            container.RegisterType<EmpDbContext>();
            container.RegisterType<IEmployeeRepository, EmployeeRepository>();
            container.RegisterType<IEmployeeService, EmployeeServiceImpl>();
            var mappingConfig = new MapperConfiguration(config => {
                config.AddProfile<MappingProfile>();
            });
            IMapper mapper = mappingConfig.CreateMapper();
            container.RegisterInstance<IMapper>(mapper);
            
            
            // register all your components with the container here
            // it is NOT necessary to register your controllers
            
            // e.g. container.RegisterType<ITestService, TestService>();
            
            GlobalConfiguration.Configuration.DependencyResolver = new UnityDependencyResolver(container);
        }
    }
}
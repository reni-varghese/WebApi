using EmployeeService.Web.Services;
using System;
using System.Net.Http;
using System.Web.Mvc;
using Unity;
using Unity.Mvc5;

namespace EmployeeService.Web
{
    public static class UnityConfig
    {
        public static void RegisterComponents()
        {
			var container = new UnityContainer();

            var httpClient = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:44321/api/employees/")
            };
            container.RegisterInstance<HttpClient>(httpClient);
            container.RegisterType<IEmployeeApiService, EmployeeApiService>();
            
            // register all your components with the container here
            // it is NOT necessary to register your controllers
            
            // e.g. container.RegisterType<ITestService, TestService>();
            
            DependencyResolver.SetResolver(new UnityDependencyResolver(container));
        }
    }
}
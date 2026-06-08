using EmployeeService.Web.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace EmployeeService.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly IEmployeeApiService _service;

        public EmployeeController(IEmployeeApiService service)
        {
            _service = service;
        }
        // GET: Employee
        public async Task<ActionResult> Index()
        {
            var employees=await _service.GetAllAsync();

            return View(employees);
        }
    }
}
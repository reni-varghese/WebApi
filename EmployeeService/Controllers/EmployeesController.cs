using EmployeeService.Models.Dtos;
using EmployeeService.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace EmployeeService.Controllers
{
    public class EmployeesController : ApiController
    {
        private readonly IEmployeeService _service;

        public EmployeesController(IEmployeeService service)
        {
            _service=service;

        }
        [HttpGet]
        public IHttpActionResult GetAll()
        {
            var employees = _service.GetAll();
            return Ok(employees);
        }
        [HttpGet]
        public IHttpActionResult GetById(int id)
        {
            var employee= _service.GetById(id);
            if (employee == null)
            {
                return NotFound();
            }
            return Ok(employee);
        }
        [HttpPost]
        public IHttpActionResult AddEmployee([FromBody] EmployeeDto empDto)
        {
            if (!ModelState.IsValid)
            {
               return BadRequest();
            }
            var result = _service.Add(empDto);
            return CreatedAtRoute("DefaultApi", new { id = result.Id }, result);

        }
        [HttpPut]
        public IHttpActionResult UpdateEmployee(int id, [FromBody] EmployeeDto empDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var result=_service.Update(id, empDto);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        [HttpDelete]
        public IHttpActionResult DeleteEmployee(int id)
        {
            var result = _service.Delete(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
       
    }
}

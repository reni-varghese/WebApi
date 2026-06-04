using EmployeeService.Data;
using EmployeeService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeService.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly EmpDbContext _context;

        public EmployeeRepository(EmpDbContext context)
        {
            _context=context;
        }
        public Employee Add(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return employee;
        }

        public Employee Delete(int id)
        {
            var employee=_context.Employees.FirstOrDefault(x => x.Id == id);
            if (employee == null)
            {
                return null;
            }
            _context.Employees.Remove(employee);
            _context.SaveChanges();
            return employee;
        }

        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            return _context.Employees.FirstOrDefault(_x => _x.Id == id);
        }

        public Employee Update(int id, Employee employee)
        {
           var existingEmployee=_context.Employees.FirstOrDefault(y => y.Id == id);
            if (existingEmployee == null)
            {
                return null;
            }
            existingEmployee.Name = employee.Name;
            existingEmployee.Gender = employee.Gender;
            existingEmployee.Age = employee.Age;
            existingEmployee.Salary = employee.Salary;
            _context.SaveChanges();
            return existingEmployee;
        }
    }
}
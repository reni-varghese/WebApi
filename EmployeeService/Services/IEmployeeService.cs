using EmployeeService.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Services
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetAll();
        EmployeeDto GetById(int id);
        EmployeeDto Add(EmployeeDto entity);
        EmployeeDto Update(int id,EmployeeDto entity);
        EmployeeDto Delete(int id);

    }
}

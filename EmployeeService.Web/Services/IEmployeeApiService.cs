using EmployeeService.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeService.Web.Services
{
    public interface IEmployeeApiService
    {
        Task<List<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto> GetByIdAsync(int id);

        Task<EmployeeDto> AddAsync(EmployeeDto employeeDto);
        Task<EmployeeDto> UpdateAsync(int id,EmployeeDto employeeDto);
        Task<EmployeeDto> DeleteAsync(int id);

    }
}

using AutoMapper;
using EmployeeService.Models;
using EmployeeService.Models.Dtos;
using EmployeeService.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeService.Services
{
    public class EmployeeServiceImpl : IEmployeeService
    {
        private readonly IEmployeeRepository _repository;
        private readonly IMapper _mapper;

        public EmployeeServiceImpl(IEmployeeRepository repository,IMapper mapper)
        {
            _repository=repository;
            _mapper = mapper;
        }
        public EmployeeDto Add(EmployeeDto entity)
        {
            var employee = _mapper.Map<Employee>(entity);
            var savedEntity = _repository.Add(employee);
            var savedDto = _mapper.Map<EmployeeDto>(savedEntity);
            return savedDto;
        }

        public EmployeeDto Delete(int id)
        {
            var employee=_repository.Delete(id);
            if (employee == null)
            {
                return null;
            }
            return _mapper.Map<EmployeeDto>(employee);

        }

        public List<EmployeeDto> GetAll()
        {
            return _mapper.Map<List<EmployeeDto>>(_repository.GetAll());
        }

        public EmployeeDto GetById(int id)
        {
            return _mapper.Map<EmployeeDto>(_repository.GetById(id));
        }

        public EmployeeDto Update(int id,EmployeeDto entity)
        {
            var employee = _mapper.Map<Employee>(entity);
            employee.Id = id;
            var updatedEmployee = _repository.Update(id, employee);
            if(updatedEmployee == null)
            {
                return null;
            }
            return _mapper.Map<EmployeeDto>(updatedEmployee);
        }
    }
}
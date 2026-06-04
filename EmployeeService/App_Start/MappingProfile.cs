using AutoMapper;
using EmployeeService.Models;
using EmployeeService.Models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeService.App_Start
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, EmployeeDto>();
            CreateMap<EmployeeDto, Employee>();
        }
    }
}
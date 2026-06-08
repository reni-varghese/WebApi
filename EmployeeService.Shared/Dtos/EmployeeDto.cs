using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EmployeeService.Models.Dtos
{
    public class EmployeeDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        public string Name { get; set; }
        [RegularExpression("(Male|Female)")]
        public string Gender { get; set; }
        [Range(18,60)]
        public int Age { get; set; }
        public decimal Salary { get; set; }
    }
}
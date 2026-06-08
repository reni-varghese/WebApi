using EmployeeService.Models.Dtos;
using Microsoft.Ajax.Utilities;
using Newtonsoft.Json;
using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace EmployeeService.Web.Services
{
    public class EmployeeApiService : IEmployeeApiService
    {
        private readonly HttpClient _httpClient;

        public EmployeeApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }
        public async Task<EmployeeDto> AddAsync(EmployeeDto employeeDto)
        {
            var json = JsonConvert.SerializeObject(employeeDto);
            var contents = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("", contents);
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(result);

        }

        public async Task<EmployeeDto> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"{id}");
            response.EnsureSuccessStatusCode();
            var result=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(result);

        }

        public async Task<List<EmployeeDto>> GetAllAsync()
        {
            var response = await _httpClient.GetAsync("");
            response.EnsureSuccessStatusCode();
            var result=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<EmployeeDto>>(result);
        }

        public async Task<EmployeeDto> GetByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"{id}");
            response.EnsureSuccessStatusCode();
            var result= await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(result);
        }

        public async Task<EmployeeDto> UpdateAsync(int id, EmployeeDto employeeDto)
        {
            var json = JsonConvert.SerializeObject(employeeDto);
            var contents=new StringContent(json, Encoding.UTF8,"application/json");
            var response = await _httpClient.PutAsync($"{id}", contents);
            response.EnsureSuccessStatusCode();
            var result=await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<EmployeeDto>(result);
        }
    }
}
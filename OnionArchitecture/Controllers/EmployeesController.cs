using BL.Dto;
using BL.Service.EmployeeService;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Metadata;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeService _employeeService;
        public EmployeesController(IEmployeeService employeeService)
        {
            _employeeService = employeeService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            var result = _employeeService.GetAll();
            return Ok(result);
        }
        [HttpGet]
        [Route(nameof(GetById))]
        public IActionResult GetById(int id)
        {
            return Ok(_employeeService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add([FromQuery]EmployeeDto employee)
        {
            return Ok(_employeeService.Add(employee));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update( EmployeeDto dto)
        {
            return Ok(_employeeService.Update(dto));
        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete(int id)
        {
            return Ok(_employeeService.Delete(id));
        }
    }
}

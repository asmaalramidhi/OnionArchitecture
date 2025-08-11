using BL.Dto;
using BL.Service;
using DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;
        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }
        [HttpGet]
        [Route("GatAll")]
        public IActionResult GetALl()
        {
            return Ok(_departmentService.GetAll());
        }
        [HttpGet]
        [Route(nameof(GetById))]
        public IActionResult GetById(int id)
        {
            return Ok(_departmentService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add(DepartmentDto dto)
        {
            return Ok(_departmentService.Add(dto));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update(DepartmentDto model)
        {
            return Ok(_departmentService.Update(model));
        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete(int id) 
        {
            return Ok(_departmentService.Delete(id));
        }  

    }
}

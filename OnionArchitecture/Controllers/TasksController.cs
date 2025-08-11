using BL.Dto;
using BL.Service.TaskService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TasksController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            //var result = _taskService.GetAll();
            //return Ok(result);
            return Ok(_taskService.GetAll());
        }
        [HttpGet]
        [Route("GetById")]
        public IActionResult Get(int id)
        {
            return Ok(_taskService.GetById(id));
        }
        [HttpPost]
        [Route("Add")]
        public IActionResult Add(TaskDto task)
        {
            return Ok(_taskService.Add(task));
        }
        [HttpPut]
        [Route("Update")]
        public IActionResult Update(TaskDto task)
        {
            return Ok(_taskService.Update(task));
        }
        [HttpDelete]
        [Route("Delete")]
        public IActionResult Delete(int id)
        {
            return Ok(_taskService.Delete(id));
        }
    }
}

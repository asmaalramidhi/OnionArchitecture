using BL.Dto;
using BL.Service.SkillService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace OnionArchitecture.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;
        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }
        [HttpGet]
        [Route("GetAll")]
        public IActionResult GetAll()
        {
            return Ok(_skillService.GetAll());
        }
        [HttpGet]
        [Route(nameof(GetById))]
        public IActionResult GetById(int id)
        {
            return Ok(_skillService.GetById(id));
        }
        [HttpPost]
        [Route(nameof(Add))]
        public IActionResult Add(SkillDto skill)
        {
            return Ok(_skillService.Add(skill));
        }
        [HttpPut]
        [Route(nameof(Update))]
        public IActionResult Update(SkillDto skill)
        {
            return Ok(_skillService.Update(skill));
        }
        [HttpDelete]
        [Route(nameof(Delete))]
        public IActionResult Delete(int id)
        {
            return Ok(_skillService.Delete(id));
        }
    }
}

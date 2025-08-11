using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dto
{
    public class SkillDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public SkillDto()
        {

        }
        public SkillDto(Skill skill)
        {


            Id = skill.Id;
            Name = skill.Name;

        }
        public Skill ConvertToModel(SkillDto dto)
        {
            var skill = new Skill()
            {
                Id = dto.Id,
                Name = dto.Name,
            };
            return skill;
        }
        public static SkillDto FromModel(Skill skill)
        {
            return new SkillDto()
            {
                Id = skill.Id,
                Name = skill.Name,
            };
        }

    }
}

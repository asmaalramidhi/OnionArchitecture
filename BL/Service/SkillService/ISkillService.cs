using BL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.SkillService
{
    public interface ISkillService
    {
        List<SkillDto> GetAll();
        SkillDto GetById(int id);
        SkillDto Add(SkillDto dto);
        SkillDto Update(SkillDto dto);
        bool Delete(int id);
    }
}

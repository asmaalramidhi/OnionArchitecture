using BL.Dto;
using DAL.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.SkillService
{
    public class SkillService : ISkillService
    {
        private readonly ApplicationDbContext _context;

        public SkillService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<SkillDto> GetAll()
        {
            return _context.Skills
                .Select(d => new SkillDto(d))
                .ToList() ?? new List<SkillDto>();
        }
        public SkillDto GetById(int id)
        {
            return _context.Skills
               .Where(d => d.Id == id)
               .Select(d => new SkillDto(d))
               .FirstOrDefault() ?? new SkillDto();

            //var data = _context.Skills
            //    .Where(d => d.Id == id)
            //    .Select(d => new SkillDto(d))
            //    .FirstOrDefault();
            //return data ?? new SkillDto();
        }
        public SkillDto Add(SkillDto dto)
        {
            var Skill = dto.ConvertToModel(dto);
            try
            {

                if (!string.IsNullOrWhiteSpace(dto.Name))
                {
                    _context.Skills.Add(Skill);
                    _context.SaveChanges();
                }
            }
            catch (IndexOutOfRangeException e)
            {
                throw new ArgumentOutOfRangeException("Can't added Skill ", e);
            }
            return new SkillDto(Skill);
        }
        public SkillDto Update(SkillDto dto)
        {
            var oldSkill = _context.Skills.FirstOrDefault(d => d.Id == dto.Id);
            if (oldSkill != null)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(dto.Name))
                    {
                        oldSkill.Name = dto.Name;
                        _context.Skills.Update(oldSkill);
                        _context.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    throw new ArgumentOutOfRangeException($"Can't update Skill Name{dto.Name} ", e);
                }
            }
            return new SkillDto(oldSkill);
        }
        public bool Delete(int id)
        {
            var IsDeleted = false;
            var Skill = _context.Skills.FirstOrDefault(e => e.Id == id);
            if (Skill != null)
            {
                _context.Remove(Skill);
                _context.SaveChanges();
                IsDeleted = true;
            }
            return IsDeleted;
        }
    }
    //public   class SkillService : ISkillService
    //   {
    //       private readonly ApplicationDbContext _context;
    //       public SkillService(ApplicationDbContext context) 
    //       { 
    //           _context = context;
    //       }
    //       public List<SkillDto> GetAll()
    //       {
    //           var data = _context.Skills
    //               .Select(s=> new SkillDto(s))
    //               .ToList();
    //           return data ?? new List<SkillDto>();
    //       }
    //       public SkillDto GetById(int id)
    //       {

    //           var data = _context.Skills
    //               .Where(s => s.Id == id)
    //               .Select(s => new SkillDto(s))
    //               .FirstOrDefault();
    //           return data ?? new SkillDto();
    //       }
    //       public SkillDto Add(SkillDto skill)
    //       {
    //           var Skill = skill.ConvertToModel(skill);
    //           _context.Skills.Add(Skill);
    //           _context.SaveChanges();
    //           return SkillDto.FromModel(Skill);
    //       }
    //       public SkillDto Update(SkillDto skill)
    //       {
    //           var oldSkill = _context.Skills.FirstOrDefault(d => d.Id == skill.Id);
    //           if (oldSkill != null)
    //           {
    //               oldSkill.Name = skill.Name;
    //               _context.Update(oldSkill);
    //               _context.SaveChanges();
    //           }
    //           return SkillDto.FromModel(oldSkill);
    //       }
    //       public bool Delete(int id)
    //       {
    //           var skill = _context.Skills.FirstOrDefault(e => e.Id == id);
    //           if (skill != null)
    //           {
    //               _context.Remove(skill);
    //               _context.SaveChanges();
    //               return true;
    //           }
    //           return false;

    //       }
}


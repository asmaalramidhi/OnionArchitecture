using DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dto
{
    public class DepartmentDto
    {
        public int Id { get; set; }
        [MaxLength(30)]
        public string Name { get; set; }
        [MaxLength(50)]
        public string? Desc { get; set; }

        public List<int> EmployeeIds { get; set; }
        public DepartmentDto()
        {

        }
        public DepartmentDto(Department department)
        {


            Id = department.Id;
            Name = department.Name;
            Desc = department.Desc;

        }
        public Department ConvertToModel(DepartmentDto dto)
        {
            var department = new Department()
            {
                Id = dto.Id,
                Name = dto.Name,
                Desc = dto.Desc,
            };
            return department;
        }
        public static DepartmentDto FromModel(Department department)
        {
            return new DepartmentDto()
            {
                Id = department.Id,
                Name = department.Name,
                Desc = department.Desc,
            };
        }
    }
}

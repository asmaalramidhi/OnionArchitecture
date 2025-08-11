using BL.Dto;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service
{
    public interface IDepartmentService
    {
        List<DepartmentDto> GetAll();
        DepartmentDto GetById(int id);
        DepartmentDto Add(DepartmentDto dto);
        DepartmentDto Update(DepartmentDto dto);
        bool Delete(int id);

    }

}

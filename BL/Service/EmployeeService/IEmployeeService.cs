using BL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.EmployeeService
{
    public interface IEmployeeService
    {
        List<EmployeeDto> GetAll();
        EmployeeDto GetById(int id);
        EmployeeDto Add(EmployeeDto dto);
        EmployeeDto Update(EmployeeDto dto);
        bool Delete(int id);

    }
}

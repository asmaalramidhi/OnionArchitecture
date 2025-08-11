using BL.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.TaskService
{
    public interface ITaskService
    {
        List<TaskDto> GetAll();
        TaskDto GetById(int id);
        TaskDto Add(TaskDto dto);
        TaskDto Update(TaskDto dto);
        bool Delete(int id);
    }
}

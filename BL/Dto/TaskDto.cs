using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = DAL.Models.Task;

namespace BL.Dto
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public DateTime Date { get; set; }
        public List<int> EmployeeIds { get; set; }
        public TaskDto()
        {

        }
        public TaskDto(Task task)
        {
            Id = task.Id;
            Name = task.Name;
            Date = task.Date;
            EmployeeIds = task.EmployeeTasks?.Select(e => e.EmployeeId).ToList();
        }
        public Task ConvertToModel(TaskDto dto)
        {
            var Task = new Task()
            {
                Id = dto.Id,
                Name = dto.Name,
                Date = dto.Date,
            };
            return Task;
        }
        public static TaskDto FromModel(Task task)
        {
            return new TaskDto()
            {
                Id = task.Id,
                Name = task.Name,
                Date = task.Date,
               
            };
        }
    }
}

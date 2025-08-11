using BL.Dto;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.TaskService
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;

        public TaskService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TaskDto> GetAll()
        {
            var task = _context.Tasks
                .Include(d => d.EmployeeTasks)
                .ToList();
            return task.Select(d => new TaskDto(d)).ToList();
            //return _context.Tasks
            //    .Select(d => new TaskDto(d))
            //    .ToList() ?? new List<TaskDto>();
        }
        public TaskDto GetById(int id)
        {
            return _context.Tasks
               .Where(d => d.Id == id)
               .Select(d => new TaskDto(d))
               .FirstOrDefault() ?? new TaskDto();

            //var data = _context.Tasks
            //    .Where(d => d.Id == id)
            //    .Select(d => new TaskDto(d))
            //    .FirstOrDefault();
            //return data ?? new TaskDto();
        }
        public TaskDto Add(TaskDto dto)
        {
            var task = dto.ConvertToModel(dto);
            _context.Tasks.Add(task);
            _context.SaveChanges();
            if (dto.EmployeeIds != null && dto.EmployeeIds.Any())
            {
                var validides = new List<int>();
                foreach (var id in dto.EmployeeIds)
                {
                    var employee = _context.Employees.FirstOrDefault(t => t.Id == id);
                    if (employee != null)
                    {
                        validides.Add(id);
                    }
                }
                foreach (var employeeId in validides)
                {
                    _context.EmployeeTasks.Add(new EmployeeTask()
                    {
                        TaskId = task.Id,
                        EmployeeId = employeeId,
                    });
                }
                _context.SaveChanges();
            }
            return new TaskDto(task);
        }
            //var Task = dto.ConvertToModel(dto);
            //try
            //{

            //    if (!string.IsNullOrWhiteSpace(dto.Name))
            //    {
            //        _context.Tasks.Add(Task);
            //        _context.SaveChanges();
            //    }
            //}
            //catch (IndexOutOfRangeException e)
            //{
            //    throw new ArgumentOutOfRangeException("Can't added Task ", e);
            //}
            //return new TaskDto(Task);
        public TaskDto Update(TaskDto dto)
        {
            var oldTask = _context.Employees.FirstOrDefault(e => e.Id == dto.Id);
            if (oldTask != null)
            {
                var newTask = dto.ConvertToModel(dto);
                oldTask.Name = newTask.Name;
                _context.Update(oldTask);
                _context.SaveChanges();
                if (dto.EmployeeIds.Any())
                {
                    var oladEmployee= _context.EmployeeTasks.Where(e => e.TaskId == dto.Id);
                    if (oladEmployee != null)
                    {
                        _context.RemoveRange(oladEmployee);
                        _context.SaveChanges();
                    }
                    var validides = new List<int>();
                    foreach (var id in dto.EmployeeIds)
                    {
                        var employee = _context.Employees.FirstOrDefault(t => t.Id == id);
                        if (employee != null)
                        {
                            validides.Add(employee.Id);
                        }
                    }
                    foreach (var employeeId in validides)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask
                        {
                            TaskId = dto.Id,
                            EmployeeId = employeeId,
                        });
                    }
                    _context.SaveChanges();
                }
                return dto;

            }
            return new TaskDto();
        }
            //var oldTask = _context.Tasks.FirstOrDefault(d => d.Id == dto.Id);
            //if (oldTask != null)
            //{
            //    try
            //    {
            //        if (!string.IsNullOrWhiteSpace(dto.Name))
            //        {
            //            oldTask.Name = dto.Name;
            //            oldTask.Date = dto.Date;
            //            _context.Tasks.Update(oldTask);
            //            _context.SaveChanges();
            //        }
            //    }
            //    catch (Exception e)
            //    {
            //        throw new ArgumentOutOfRangeException($"Can't update Task Name{dto.Name} ", e);
            //    }
            //}
            //return new TaskDto(oldTask);
        public bool Delete(int id)
        {
            var IsDeleted = false;
            var Task = _context.Tasks.FirstOrDefault(e => e.Id == id);
            if (Task != null)
            {
                _context.Remove(Task);
                _context.SaveChanges();
                IsDeleted = true;
            }
            return IsDeleted;
        }

        //public class TaskService : ITaskService
        //{
        //    private readonly ApplicationDbContext _context;
        //    public TaskService(ApplicationDbContext context)
        //    {
        //        _context = context;
        //    }

        //    public List<TaskDto> GetAll()
        //    {
        //        var data = _context.Tasks
        //            .Select(t=> new TaskDto(t))
        //            .ToList();
        //        return data ?? new List<TaskDto> ();
        //    }
        //    public TaskDto GetById(int id)
        //    {

        //        var data = _context.Tasks
        //            .Where(t => t.Id == id)
        //            .Select(t => new TaskDto(t))
        //            .FirstOrDefault();
        //        return data ?? new TaskDto();
        //    }
        //    public TaskDto Add(TaskDto task)
        //    {
        //        var Task = task.ConvertToModel(task);
        //        _context.Tasks.Add(Task);
        //        _context.SaveChanges();
        //        return TaskDto.FromModel(Task);
        //    }
        //    public TaskDto Update(TaskDto task)
        //    {
        //        var oldTask = _context.Tasks.FirstOrDefault(d => d.Id == task.Id);
        //        if (oldTask != null)
        //        {
        //            oldTask.Name = task.Name;
        //            oldTask.Date = task.Date;
        //            _context.Update(oldTask);
        //            _context.SaveChanges();
        //        }
        //        return TaskDto.FromModel(oldTask);
        //    }
        //    public bool Delete(int id)
        //    {
        //        var task = _context.Tasks.FirstOrDefault(e => e.Id == id);
        //        if (task != null)
        //        {
        //            _context.Remove(task);
        //            _context.SaveChanges();
        //            return true;
        //        }
        //        return false;

        //    }
    }
}

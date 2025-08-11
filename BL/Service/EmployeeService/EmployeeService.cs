using BL.Dto;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.EmployeeService
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        public  EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List< EmployeeDto> GetAll()
        {
            var employee = _context.Employees
                .Include(d=>d.Department)
                .Include(e=>e.EmployeeTasks)
                .ToList();
            return employee.Select(e => new EmployeeDto(e)).ToList();
            //return _context.Employees
            //    .Select(d => new EmployeeDto(d))
            //    .ToList() ?? new List<EmployeeDto>();
        }
        public  EmployeeDto GetById(int id)
        {
            return _context. Employees
               .Where(d => d.Id == id)
               .Select(d => new  EmployeeDto(d))
               .FirstOrDefault() ?? new  EmployeeDto();

            //var data = _context. Employees
            //    .Where(d => d.Id == id)
            //    .Select(d => new  EmployeeDto(d))
            //    .FirstOrDefault();
            //return data ?? new  EmployeeDto();
        }
        public EmployeeDto Add(EmployeeDto dto)
        {
                var employee = dto.ConvertToModel(dto);
                _context.Employees.Add(employee);
                _context.SaveChanges();
                if (dto.TaskIds != null && dto.TaskIds.Any())
                {
                var validIds = new List<int>();
                foreach (var id in dto.TaskIds)
                {
                    var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
                    if (task != null)
                    {
                        validIds.Add(id);
                    }
                }
                foreach (var taskId in validIds)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask()
                        {
                            TaskId = taskId,
                            EmployeeId = employee.Id
                        });
                    }

                    _context.SaveChanges();
                }
                return new EmployeeDto(employee);
        }

        //var Employee = dto.ConvertToModel(dto);
        //try
        //{
        //    if (!string.IsNullOrWhiteSpace(dto.Name))
        //    {
        //        _context.Employees.Add(Employee);
        //        _context.SaveChanges();
        //    }
        //}
        //catch (IndexOutOfRangeException e)
        //{
        //    throw new ArgumentOutOfRangeException("Can't added  Employee ", e);
        //}
        //return new EmployeeDto(Employee);
        public EmployeeDto Update(EmployeeDto dto)
        {
            var oldEmployee = _context.Employees.FirstOrDefault(e => e.Id == dto.Id);
            if (oldEmployee != null)
            {
                var newEmployee = dto.ConvertToModel(dto);
                oldEmployee.Name = newEmployee.Name;
                oldEmployee.SSN = newEmployee.SSN;
                _context.Update(oldEmployee);
                _context.SaveChanges();
                if (dto.TaskIds.Any())
                {
                    var oladTask = _context.EmployeeTasks.Where(e => e.EmployeeId == dto.Id);
                    if (oladTask != null)
                    {
                        _context.RemoveRange(oladTask);
                        _context.SaveChanges();
                    }
                    var validides = new List<int>();
                    foreach (var id in dto.TaskIds)
                    {
                        var task = _context.Employees.FirstOrDefault(t => t.Id == id);
                        if (task != null)
                        {
                            validides.Add(task.Id);
                        }
                    }
                    foreach (var taskId in validides)
                    {
                        _context.EmployeeTasks.Add(new EmployeeTask
                        {
                            TaskId = taskId,
                            EmployeeId = dto.Id
                        });
                    }
                    _context.SaveChanges();
                }
                return dto;
                
            }
            return new EmployeeDto();
        }
                //var oldEmployee = _context. Employees.FirstOrDefault(d => d.Id == dto.Id);
                //if (oldEmployee != null)
                //{
                //    try
                //    {
                //        if (!string.IsNullOrWhiteSpace(dto.Name))
                //        {
                //            oldEmployee.Name = dto.Name;
                //            oldEmployee.SSN = dto.SSN;
                //            oldEmployee.DepartmentId = dto.DepartmentId;
                //            _context. Employees.Update(oldEmployee);
                //            _context.SaveChanges();
                //        }
                //    }
                //    catch (Exception e)
                //    {
                //        throw new ArgumentOutOfRangeException($"Can't update  Employee Name{dto.Name} ", e);
                //    }
                //}
                //return new  EmployeeDto(oldEmployee);
        public bool Delete(int id)
        {
            var IsDeleted = false;
            var  Employee = _context. Employees.FirstOrDefault(e => e.Id == id);
            if ( Employee != null)
            {
                _context.Remove( Employee);
                _context.SaveChanges();
                IsDeleted = true;
            }
            return IsDeleted;
        }

        //private readonly ApplicationDbContext _context;
        //public EmployeeService(ApplicationDbContext context)
        //{
        //    _context = context;
        //}
        //public List<EmployeeDto> GetAll()
        //{
        //    var data = _context.Employees
        //        .Select(e => new EmployeeDto(e))
        //        .ToList();
        //    return data ?? new List<EmployeeDto>();
        //}
        //public EmployeeDto GetById(int id)
        //{

        //    var data = _context.Employees
        //        .Where(e => e.Id == id)
        //        .Select(e => new EmployeeDto(e))
        //        .FirstOrDefault();
        //    return data ?? new EmployeeDto();
        //}
        //public EmployeeDto Add(EmployeeDto employee)
        //{
        //    var Employee = employee.ConvertToModel(employee);
        //    _context.Employees.Add(Employee);
        //    _context.SaveChanges();
        //    return EmployeeDto.FromModel(Employee);
        //}
        //public EmployeeDto Update(EmployeeDto employee)
        //{
        //    var oldEmployee = _context.Employees.FirstOrDefault(d => d.Id == employee.Id);
        //    if (oldEmployee != null)
        //    {
        //        oldEmployee.Name = employee.Name;
        //        oldEmployee.SSN = employee.SSN;
        //        _context.Update(oldEmployee);
        //        _context.SaveChanges();
        //    }
        //    return EmployeeDto.FromModel(oldEmployee);
        //}
        //public bool Delete(int id)
        //{
        //    var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
        //    if (employee != null)
        //    {
        //        _context.Remove(employee);
        //        _context.SaveChanges();
        //        return true;
        //    }
        //    return false;

        //}
    }
}

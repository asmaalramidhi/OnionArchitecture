using BL.Dto;
using DAL.Data;
using DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BL.Service
{
    public class DepartmentService : IDepartmentService
    {
        private readonly ApplicationDbContext _context;

        public DepartmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<DepartmentDto> GetAll()
        {
            return _context.Departments
                .Select(d => new DepartmentDto(d))
                .ToList() ?? new List<DepartmentDto>();
        }
        public DepartmentDto GetById(int id)
        {
            return _context.Departments
               .Where(d => d.Id == id)
               .Select(d => new DepartmentDto(d))
               .FirstOrDefault() ?? new DepartmentDto();

            //var data = _context.Departments
            //    .Where(d => d.Id == id)
            //    .Select(d => new DepartmentDto(d))
            //    .FirstOrDefault();
            //return data ?? new DepartmentDto();
        }
        public DepartmentDto Add(DepartmentDto dto)
        {
            var Department = dto.ConvertToModel(dto);
            try {
               
                if (!string.IsNullOrWhiteSpace(dto.Name))
                {
                    _context.Departments.Add(Department);
                    _context.SaveChanges();
                }
            }
            catch (IndexOutOfRangeException e)
            {
                throw new ArgumentOutOfRangeException("Can't added Department ", e);
            }
            return new DepartmentDto(Department);
        }
        public DepartmentDto Update(DepartmentDto dto)
        {
            var oldDepartment = _context.Departments.FirstOrDefault(d => d.Id == dto.Id);
            if (oldDepartment != null)
            {
                try
                {
                    if (!string.IsNullOrWhiteSpace(dto.Name))
                    {
                        oldDepartment.Name = dto.Name;
                        oldDepartment.Desc = dto.Desc;
                        _context.Departments.Update(oldDepartment);
                        _context.SaveChanges();
                    }
                }
                catch (Exception e)
                {
                    throw new ArgumentOutOfRangeException($"Can't update Department Name{dto.Name} ", e);
                }
            }
            return new DepartmentDto(oldDepartment);
        }
        public bool Delete(int id)
        {
            var IsDeleted = false;
            var department = _context.Departments.FirstOrDefault(e => e.Id == id);
            if (department != null)
            {
                _context.Remove(department);
                _context.SaveChanges();
                IsDeleted = true;
            }
            return IsDeleted;
        }
    }
}

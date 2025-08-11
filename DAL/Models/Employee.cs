using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string SSN { get; set; }

        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public ICollection<EmployeeTask>? EmployeeTasks { get; set; }
    }
}

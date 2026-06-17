using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day1.Models
{
    public class Staff
    {
        [Key]
        [MinLength(10), MaxLength(15)]
        public string staffId { get; set; }
        [Required]
        public string staffName { get; set; }
        [Required]
        public string Surname { get; set; }
        [Required]
        public string staffPhone { get; set; }
        [Required]
        public int HoursWorked { get; set; }
        public Department department { get; set; }
        public int DepartmentID { get; set; }
        public double staffWage { get; set; }


        public string GetDepartmentName()
        {
            GeekedOnDBContext Db = new GeekedOnDBContext();
            var DName = (from D in Db.department
                         where D.DepartmentId == DepartmentID
                         select D.DepartmentName).Single();
            return DName;
        }

        public double CalcWages()
        {
            double total = 0;
            if(GetDepartmentName()=="IT")
            {
                staffWage = 50 * HoursWorked;
            }
            else if (GetDepartmentName()=="HR")
            {
                staffWage = 40 * HoursWorked;
            }
            return staffWage;
        }


    }
}

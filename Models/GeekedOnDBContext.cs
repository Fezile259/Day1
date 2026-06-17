using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Day1.Models
{
    public class GeekedOnDBContext:DbContext
    {
        public GeekedOnDBContext() : base("GeekedOn")
        {

        }
        public DbSet<Staff>staff { get; set; }
        public DbSet<Department>department { get; set; }
    }
}
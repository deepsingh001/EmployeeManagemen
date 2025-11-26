using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EmployeeMS.Models
{
    public class Admin
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string Designation { get; set; }
    }
}
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace employe_registration
{
    public class EMPLOYEE
    {
        public int EmpID { get; set; }
        public string? EmpName { get; set; }
        public string? fatherName { get; set; }
        public string? CNIC { get; set; }
        public string? designation { get; set; }

        public int salary { get; set; }
        public DateTime DateTime { get; set; }

    }

}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
namespace employe_registration
{
    public class Employeecontext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EmployeeDB;Integrated Security=True;Encrypt=False");
        }
        public DbSet<EMPLOYEE> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EMPLOYEE>(entity =>
            {
                entity.HasKey(e => e.EmpID);

            });
            modelBuilder.Entity<EMPLOYEE>().Property(s => s.EmpID).ValueGeneratedNever();

        }
    }
}
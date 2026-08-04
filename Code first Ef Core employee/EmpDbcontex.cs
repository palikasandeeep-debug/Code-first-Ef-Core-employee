using Code_first_Ef_Core_employee.Models;
using Microsoft.EntityFrameworkCore;

namespace Code_first_Ef_Core_employee
{
    public class EmpDbcontex:DbContext
        
    {
        public EmpDbcontex(DbContextOptions<EmpDbcontex> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }

    }
}

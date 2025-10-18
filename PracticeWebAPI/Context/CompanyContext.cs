namespace PracticeWebAPI.Context
{
    using Microsoft.EntityFrameworkCore;
    using PracticeWebAPI.Models;

    public class CompanyContext
        : DbContext
    {
        public CompanyContext(DbContextOptions options)
            : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
    }
}

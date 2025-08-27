using DepartmentApi.models;
using Microsoft.EntityFrameworkCore;

namespace DepartmentApi.Context
{
    public class AppDbContext : DbContext

    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Manager> Managers { get; set; }

    }
}
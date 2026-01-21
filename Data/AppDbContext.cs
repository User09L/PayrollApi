using Microsoft.EntityFrameworkCore;
using PayrollApi.Models;
using System.Collections.Generic;

namespace PayrollApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Employee> Employees { get; set; }
    }
}
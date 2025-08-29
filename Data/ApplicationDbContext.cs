using Microsoft.EntityFrameworkCore;
using StudentManagement.Cqrs.Api.Controllers;
using StudentManagement.Cqrs.Api.Models;

namespace StudentManagement.Cqrs.Api.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Student> Students { get; set; }
       
    }
}

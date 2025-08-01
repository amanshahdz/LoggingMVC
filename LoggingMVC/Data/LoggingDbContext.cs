using LoggingMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace LoggingMVC.Data
{
    public class LoggingDbContext :DbContext
    {
        public LoggingDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<RequestLog> RequestLog { get; set; }
        public DbSet<ExceptionLog> ExceptionLog { get; set; }
    }
}

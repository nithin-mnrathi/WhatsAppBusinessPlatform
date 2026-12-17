
using Microsoft.EntityFrameworkCore;
using WhatsAppBusinessPlatform.Models;

namespace WhatsAppBusinessPlatform.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<FormSubmission> FormSubmissions { get; set; }
    }
}


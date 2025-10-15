using Microsoft.EntityFrameworkCore;

namespace Stock_Management_WEB_API_Code_First_Ass_7.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Peripheral> Peripherals { get; set; }
    }
}

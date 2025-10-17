using Microsoft.EntityFrameworkCore;

namespace Demo6.Models
{
    public class NthCFContext:DbContext
    {
        public NthCFContext(DbContextOptions<NthCFContext> options):base(options) { }

        public DbSet<NthLoai_San_Pham> NthLoai_San_Phams { get; set; }
        public DbSet<NthSan_Pham> NthSan_Phams { get; set; }
    }
}

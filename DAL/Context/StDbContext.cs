using System.Data.Entity;
using DAL.Models;

namespace DAL.Context
{
    public class StDbContext : DbContext
    {
        public DbSet<Stu> Students { get; set; }
        public DbSet<att> Atts { get; set; }
        public DbSet<cls> Classes { get; set; }

        public StDbContext() : base("StDbContext") 
        {
        }
    }
}

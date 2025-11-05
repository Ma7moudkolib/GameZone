using GameZone.Models;
using Microsoft.EntityFrameworkCore;

namespace GameZone.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options) { }
        public DbSet<Game> Game { get; set; }
        public DbSet<Devices> Devices { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<GameDevice> GameDevices { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new List<Category>()
            {
                new Category { Id = 1, Name="Sports" },
                new Category { Id = 2, Name="Action" },
                new Category { Id = 3, Name="Adventure" },
                new Category { Id = 4, Name="Racing" },
                new Category { Id = 5, Name="Fighting" },
                new Category { Id = 6, Name="Film" },
            });
            modelBuilder.Entity<Devices>().HasData(new List<Devices>
            {
                new Devices { Id = 1,Name ="PlayStation",Icone="bi bi-playstation"},
                new Devices { Id = 2,Name ="XBox",Icone="bi bi-xbox"},
                new Devices { Id = 3,Name ="Nintendo Switch",Icone="bi bi-nintendo-switch"},
                new Devices { Id = 4,Name ="PC",Icone="bi bi-pc-display"},
            });
            modelBuilder.Entity<GameDevice>().HasKey(e => new { e.DeviceId, e.GamesId });
            base.OnModelCreating(modelBuilder);
        }

    }
}

using Microsoft.EntityFrameworkCore;
using AthexPix.Models;
using AthexPix.Helpers;

namespace AthexPix.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Wallpaper> Wallpapers { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<Wallpaper>()
                .HasOne(w => w.Category)
                .WithMany(c => c.Wallpapers)
                .HasForeignKey(w => w.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed Categories
            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Linux" },
                new Category { Id = 2, Name = "Nature" },
                new Category { Id = 3, Name = "Anime" },
                new Category { Id = 4, Name = "Cars" },
                new Category { Id = 5, Name = "Minimal" },
                new Category { Id = 6, Name = "Space" }
            };

            modelBuilder.Entity<Category>().HasData(categories);

            // Seed Admin User
            modelBuilder.Entity<User>().HasData(

                new User
                {
                    Id = 2,
                    Username = "Athex",//main Admin
                    PasswordHash = PasswordHasher.HashPassword("Athexdev"),
                    Role = "Admin"
                },
                new User
                {
                    Id = 1,
                    Username = "rohan",//Friend admin
                    PasswordHash = PasswordHasher.HashPassword("Rohan@123"),
                    Role = "Admin"
                }
            );

            // Seed Wallpapers
            modelBuilder.Entity<Wallpaper>().HasData(
                new Wallpaper { Id = 1, Title = "Misty Mountains", CategoryId = 2, Resolution = "HD", Src = "https://images.unsplash.com/photo-1472214103451-9374bd1c798e?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 2, Title = "Linux Distro", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876369.png" },
                new Wallpaper { Id = 3, Title = "McLaren P1", CategoryId = 4, Resolution = "4K", Src = "https://pixelz.cc/wp-content/uploads/2023/11/mclaren-artura-trophy-uhd-4k-wallpaper.jpg" },
                new Wallpaper { Id = 4, Title = "Tux Minimal", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876370.png" },
                new Wallpaper { Id = 5, Title = "Minimal Abstract", CategoryId = 5, Resolution = "4K", Src = "https://images.unsplash.com/photo-1494438639946-1ebd1d20bf85?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 6, Title = "Arch Linux", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876371.png" },
                new Wallpaper { Id = 7, Title = "Deep Space", CategoryId = 6, Resolution = "8K", Src = "https://images.unsplash.com/photo-1451187580459-43490279c0fa?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 8, Title = "Kali Dragon", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876372.png" },
                new Wallpaper { Id = 9, Title = "Asta Black-Clover", CategoryId = 3, Resolution = "HD", Src = "https://4kwallpapers.com/images/walls/thumbs_2t/22972.jpg" },
                new Wallpaper { Id = 10, Title = "System Code", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876373.png" },
                new Wallpaper { Id = 11, Title = "Forest Path", CategoryId = 2, Resolution = "HD", Src = "https://images.unsplash.com/photo-1441974231531-c6227db76b6e?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 12, Title = "Debian Swirl", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876374.png" },
                new Wallpaper { Id = 13, Title = "JDM Legend", CategoryId = 4, Resolution = "4K", Src = "https://images.unsplash.com/photo-1568605117036-5fe5e7bab0b7?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 14, Title = "Ubuntu Splash", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876375.png" },
                new Wallpaper { Id = 15, Title = "Clean Desk", CategoryId = 5, Resolution = "4K", Src = "https://images.unsplash.com/photo-1499951360447-b19be8fe80f5?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 16, Title = "Fedora Blue", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876376.png" },
                new Wallpaper { Id = 17, Title = "Nebula", CategoryId = 6, Resolution = "4K", Src = "https://images.unsplash.com/photo-1462331940025-496dfbfc7564?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 18, Title = "Linux Mint", CategoryId = 1, Resolution = "4K", Src = "/uploads/uwp4876377.png" },
                new Wallpaper { Id = 19, Title = "Winter Snow", CategoryId = 2, Resolution = "4K", Src = "https://images.unsplash.com/photo-1478131143081-80f7f84ca84d?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 20, Title = "Luffy One-Piece", CategoryId = 3, Resolution = "HD", Src = "https://4kwallpapers.com/images/walls/thumbs_2t/22500.jpg" },
                new Wallpaper { Id = 21, Title = "Ferrari", CategoryId = 4, Resolution = "HD", Src = "https://images.unsplash.com/photo-1592198084033-aade902d1aae?auto=format&fit=crop&w=800&q=80" },
                new Wallpaper { Id = 22, Title = "Sung JinWoo", CategoryId = 3, Resolution = "HD", Src = "https://4kwallpapers.com/images/walls/thumbs/19518.png" },
                new Wallpaper { Id = 23, Title = "White Space", CategoryId = 5, Resolution = "4K", Src = "https://images.unsplash.com/photo-1512314889357-e157c22f938d?auto=format&fit=crop&w=800&q=80" }
            );
        }
    }
}

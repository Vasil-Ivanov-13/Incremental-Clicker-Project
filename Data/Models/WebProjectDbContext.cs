using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace WebProject.Data.Models
{
    public class WebProjectDbContext : IdentityDbContext<ApplicationUser>
    {
        public WebProjectDbContext(DbContextOptions<WebProjectDbContext> options)
            : base(options)
        {

        }

        public virtual DbSet<Player> Players { get; set; } = null!;

        public virtual DbSet<Enemy> Enemies { get; set; } = null!;

        public virtual DbSet<Item> Items { get; set; } = null!;
        public virtual DbSet<StatUpgrade> Upgrades { get; set; } = null!;
        public virtual DbSet<ApplicationUser> ApplicationUsers { get; set; } = null!;
        public virtual DbSet<PlayersItems> PlayersItems { get; set; } = null!;

        public virtual DbSet<PlayersStatUpgrades> PlayersStatUpgrades { get; set; } = null!;


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           //
           // modelBuilder.Entity<Player>()
           //     .HasOne(p => p.WeaponItem)
           //     .WithOne(w => w.Player)
           //     .HasForeignKey<WeaponItem>(w => w.PlayerId)
           //     .OnDelete(DeleteBehavior.Cascade);
           //
           // modelBuilder.Entity<Player>()
           //     .HasOne(p => p.ArmourItem)
           //     .WithOne(a => a.Player)
           //     .HasForeignKey<ArmourItem>(a => a.PlayerId)
           //     .OnDelete(DeleteBehavior.Cascade);
           //
           modelBuilder.Entity<ApplicationUser>()
               .HasOne(u => u.Player)
               .WithOne(p => p.User)
               .HasForeignKey<Player>(p => p.UserId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PlayersItems>()
                .HasKey(pi => new { pi.PlayerId, pi.ItemId });

            modelBuilder.Entity<PlayersStatUpgrades>()
                .HasKey(pu => new { pu.PlayerId, pu.StatUpgradeId });
        }

      
    }
}

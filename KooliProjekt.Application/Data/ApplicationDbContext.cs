using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<Order> Orders { get; set; } = null!;
        public DbSet<OrderLine> OrderLines { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<User> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Unikaalsed nimed (skeemis "Unikaalne = +")
            modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Name).IsUnique();

            // Rahasummade täpsus
            modelBuilder.Entity<Product>().Property(p => p.BasePrice).HasPrecision(18, 2);
            modelBuilder.Entity<Product>().Property(p => p.DiscountPercentage).HasPrecision(5, 2);
            modelBuilder.Entity<OrderLine>().Property(l => l.UnitPrice).HasPrecision(18, 2);
            modelBuilder.Entity<Order>().HasIndex(o => o.UserId);

            modelBuilder.Entity<Order>()
                .HasOne(o => o.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ära kustuta tooteid koos kategooriaga ega tellimusridu koos tootega
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OrderLine>()
                .HasOne(l => l.Product)
                .WithMany(p => p.OrderLines)
                .HasForeignKey(l => l.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Tellimuse kustutamisel kustuvad ka tema read (jääb vaikimisi cascade)
            modelBuilder.Entity<OrderLine>()
                .HasOne(l => l.Order)
                .WithMany(o => o.OrderLines)
                .HasForeignKey(l => l.OrderId);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    UserName = "demoAdmin",
                    PasswordHash = "ze9SsRUai6hrknOSO2hgGuNowTIc4RTWzvzaOxNAoMzSvmd8p7NI9TSWQL3207X+",
                    IsAdmin = true
                },
                new User
                {
                    Id = 2,
                    UserName = "demoUser",
                    PasswordHash = "ymx14B7sPPARM43YB/sDWXF6VpnWkBsU/gIwNoB7YAsIX94U7yaxiUUYLB4SxB4f",
                    IsAdmin = false
                });
        }
    }
}

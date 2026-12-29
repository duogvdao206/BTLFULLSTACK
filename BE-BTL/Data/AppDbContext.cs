using Microsoft.EntityFrameworkCore;
using TraSua.Api.Entities;

namespace TraSua.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Branch> Branches => Set<Branch>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<RecipeItem> RecipeItems => Set<RecipeItem>();
    public DbSet<BranchStock> BranchStocks => Set<BranchStock>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
        => builder.Properties<decimal>().HavePrecision(18, 2);

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(x => x.Username).IsUnique();
        b.Entity<Branch>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Ingredient>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Product>().HasIndex(x => x.Name).IsUnique();
        b.Entity<Order>().HasIndex(x => new { x.CreatedAt, x.BranchId });

        b.Entity<RecipeItem>().HasKey(x => new { x.ProductId, x.IngredientId });
        b.Entity<BranchStock>().HasKey(x => new { x.BranchId, x.IngredientId });

        // Không cho xóa dữ liệu đang được dùng ở nơi khác
        b.Entity<User>().HasOne(x => x.Branch).WithMany()
            .HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Order>().HasOne(x => x.Branch).WithMany()
            .HasForeignKey(x => x.BranchId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<OrderItem>().HasOne(x => x.Product).WithMany()
            .HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<RecipeItem>().HasOne(x => x.Ingredient).WithMany()
            .HasForeignKey(x => x.IngredientId).OnDelete(DeleteBehavior.Restrict);
    }
}

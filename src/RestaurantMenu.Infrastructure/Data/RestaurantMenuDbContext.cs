using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Domain.Entities;

namespace RestaurantMenu.Infrastructure.Data;

/// <summary>
/// Database context for the Restaurant Menu application
/// </summary>
public class RestaurantMenuDbContext : DbContext
{
    /// <summary>
    /// Initializes a new instance of the RestaurantMenuDbContext class
    /// </summary>
    /// <param name="options">The database context options</param>
    public RestaurantMenuDbContext(DbContextOptions<RestaurantMenuDbContext> options) : base(options)
    {
    }

    /// <summary>
    /// Gets or sets the Restaurants DbSet
    /// </summary>
    public DbSet<Restaurant> Restaurants { get; set; } = null!;

    /// <summary>
    /// Gets or sets the Categories DbSet
    /// </summary>
    public DbSet<Category> Categories { get; set; } = null!;

    /// <summary>
    /// Gets or sets the MenuItems DbSet
    /// </summary>
    public DbSet<MenuItem> MenuItems { get; set; } = null!;

    /// <summary>
    /// Gets or sets the MenuItemPriceVariants DbSet
    /// </summary>
    public DbSet<MenuItemPriceVariant> MenuItemPriceVariants { get; set; } = null!;

    /// <summary>
    /// Configures the model relationships and constraints
    /// </summary>
    /// <param name="modelBuilder">The model builder</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure Restaurant entity
        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Tagline).HasMaxLength(500);
            entity.Property(e => e.Address).HasMaxLength(1000);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Hours).HasMaxLength(500);
            entity.Property(e => e.Website).HasMaxLength(500);
            entity.Property(e => e.Instagram).HasMaxLength(100);
            entity.Property(e => e.Facebook).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Global query filter for soft delete
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Index for performance
            entity.HasIndex(e => e.IsActive);
        });

        // Configure Category entity
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Foreign key relationship
            entity.HasOne(e => e.Restaurant)
                  .WithMany(e => e.Categories)
                  .HasForeignKey(e => e.RestaurantId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Global query filter for soft delete
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Indexes for performance
            entity.HasIndex(e => e.RestaurantId);
            entity.HasIndex(e => new { e.RestaurantId, e.SortOrder });
            entity.HasIndex(e => e.IsAvailable);
        });

        // Configure MenuItem entity
        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).IsRequired().HasMaxLength(2000);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            entity.Property(e => e.ImageUrl).HasMaxLength(1000);
            entity.Property(e => e.Allergens).HasMaxLength(1000);
            entity.Property(e => e.DietaryTags).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Foreign key relationship
            entity.HasOne(e => e.Category)
                  .WithMany(e => e.MenuItems)
                  .HasForeignKey(e => e.CategoryId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Global query filter for soft delete
            entity.HasQueryFilter(e => !e.IsDeleted);

            // Indexes for performance
            entity.HasIndex(e => e.CategoryId);
            entity.HasIndex(e => new { e.CategoryId, e.SortOrder });
            entity.HasIndex(e => e.IsAvailable);
            entity.HasIndex(e => e.IsFeatured);
            entity.HasIndex(e => e.Name); // For search functionality
        });

        // Configure MenuItemPriceVariant entity
        modelBuilder.Entity<MenuItemPriceVariant>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(10,2)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");

            // Foreign key relationship
            entity.HasOne(e => e.MenuItem)
                  .WithMany(e => e.PriceVariants)
                  .HasForeignKey(e => e.MenuItemId)
                  .OnDelete(DeleteBehavior.Cascade);

            // Indexes for performance
            entity.HasIndex(e => e.MenuItemId);
            entity.HasIndex(e => new { e.MenuItemId, e.SortOrder });
            entity.HasIndex(e => e.IsAvailable);
        });
    }

    /// <summary>
    /// Override SaveChanges to automatically update UpdatedAt timestamps
    /// </summary>
    /// <returns>The number of state entries written to the database</returns>
    public override int SaveChanges()
    {
        UpdateTimestamps();
        return base.SaveChanges();
    }

    /// <summary>
    /// Override SaveChangesAsync to automatically update UpdatedAt timestamps
    /// </summary>
    /// <param name="cancellationToken">The cancellation token</param>
    /// <returns>The number of state entries written to the database</returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        UpdateTimestamps();
        return await base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Updates the UpdatedAt timestamp for modified entities
    /// </summary>
    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified);

        foreach (var entry in entries)
        {
            if (entry.Entity is Restaurant restaurant)
                restaurant.UpdatedAt = DateTime.UtcNow;
            else if (entry.Entity is Category category)
                category.UpdatedAt = DateTime.UtcNow;
            else if (entry.Entity is MenuItem menuItem)
                menuItem.UpdatedAt = DateTime.UtcNow;
            else if (entry.Entity is MenuItemPriceVariant priceVariant)
                priceVariant.UpdatedAt = DateTime.UtcNow;
        }
    }
}
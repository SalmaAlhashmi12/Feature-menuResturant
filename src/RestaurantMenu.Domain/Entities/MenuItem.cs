using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantMenu.Domain.Entities;

/// <summary>
/// Represents a menu item entity
/// </summary>
public class MenuItem
{
    /// <summary>
    /// Gets or sets the unique identifier for the menu item
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the menu item name
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the menu item description
    /// </summary>
    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the base price of the menu item
    /// </summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the image URL for the menu item
    /// </summary>
    [MaxLength(1000)]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets the spice level (0-3)
    /// </summary>
    public int SpiceLevel { get; set; } = 0;

    /// <summary>
    /// Gets or sets whether the item is featured
    /// </summary>
    public bool IsFeatured { get; set; } = false;

    /// <summary>
    /// Gets or sets whether the menu item is available
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the menu item is deleted (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Gets or sets the sort order for display within category
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets the category ID this menu item belongs to
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Gets or sets the allergens information (JSON string)
    /// </summary>
    [MaxLength(1000)]
    public string? Allergens { get; set; }

    /// <summary>
    /// Gets or sets the dietary tags (JSON string)
    /// </summary>
    [MaxLength(500)]
    public string? DietaryTags { get; set; }

    /// <summary>
    /// Gets or sets the creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the last update date
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for category
    /// </summary>
    public virtual Category Category { get; set; } = null!;

    /// <summary>
    /// Navigation property for price variants
    /// </summary>
    public virtual ICollection<MenuItemPriceVariant> PriceVariants { get; set; } = new List<MenuItemPriceVariant>();
}
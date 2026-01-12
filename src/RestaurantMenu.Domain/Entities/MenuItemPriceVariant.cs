using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantMenu.Domain.Entities;

/// <summary>
/// Represents a price variant for a menu item (e.g., small/large, half dozen/dozen)
/// </summary>
public class MenuItemPriceVariant
{
    /// <summary>
    /// Gets or sets the unique identifier for the price variant
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the variant name (e.g., "Small", "Large", "Half Dozen")
    /// </summary>
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price for this variant
    /// </summary>
    [Column(TypeName = "decimal(10,2)")]
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the sort order for display
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets whether this variant is available
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Gets or sets the menu item ID this variant belongs to
    /// </summary>
    public int MenuItemId { get; set; }

    /// <summary>
    /// Gets or sets the creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the last update date
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for menu item
    /// </summary>
    public virtual MenuItem MenuItem { get; set; } = null!;
}
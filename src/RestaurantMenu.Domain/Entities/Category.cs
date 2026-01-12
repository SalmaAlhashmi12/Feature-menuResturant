using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Domain.Entities;

/// <summary>
/// Represents a menu category entity
/// </summary>
public class Category
{
    /// <summary>
    /// Gets or sets the unique identifier for the category
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the category title
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the category description
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the sort order for display
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets whether the category is available
    /// </summary>
    public bool IsAvailable { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the category is deleted (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Gets or sets the restaurant ID this category belongs to
    /// </summary>
    public int RestaurantId { get; set; }

    /// <summary>
    /// Gets or sets the creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the last update date
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for restaurant
    /// </summary>
    public virtual Restaurant Restaurant { get; set; } = null!;

    /// <summary>
    /// Navigation property for menu items
    /// </summary>
    public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
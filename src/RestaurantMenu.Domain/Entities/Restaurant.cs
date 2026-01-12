using System.ComponentModel.DataAnnotations;

namespace RestaurantMenu.Domain.Entities;

/// <summary>
/// Represents a restaurant entity
/// </summary>
public class Restaurant
{
    /// <summary>
    /// Gets or sets the unique identifier for the restaurant
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the restaurant name
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the restaurant tagline
    /// </summary>
    [MaxLength(500)]
    public string? Tagline { get; set; }

    /// <summary>
    /// Gets or sets the restaurant address
    /// </summary>
    [MaxLength(1000)]
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the restaurant phone number
    /// </summary>
    [MaxLength(50)]
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the restaurant operating hours
    /// </summary>
    [MaxLength(500)]
    public string? Hours { get; set; }

    /// <summary>
    /// Gets or sets the restaurant website URL
    /// </summary>
    [MaxLength(500)]
    public string? Website { get; set; }

    /// <summary>
    /// Gets or sets the Instagram handle
    /// </summary>
    [MaxLength(100)]
    public string? Instagram { get; set; }

    /// <summary>
    /// Gets or sets the Facebook page
    /// </summary>
    [MaxLength(100)]
    public string? Facebook { get; set; }

    /// <summary>
    /// Gets or sets whether the restaurant is active
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Gets or sets whether the restaurant is deleted (soft delete)
    /// </summary>
    public bool IsDeleted { get; set; } = false;

    /// <summary>
    /// Gets or sets the creation date
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Gets or sets the last update date
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Navigation property for categories
    /// </summary>
    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
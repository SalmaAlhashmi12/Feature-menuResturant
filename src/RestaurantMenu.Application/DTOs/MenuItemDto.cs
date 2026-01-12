namespace RestaurantMenu.Application.DTOs;

/// <summary>
/// Data transfer object for menu item information
/// </summary>
public class MenuItemDto
{
    /// <summary>
    /// Gets or sets the menu item ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the menu item name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the menu item description
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the base price
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the image URL
    /// </summary>
    public string? ImageUrl { get; set; }

    /// <summary>
    /// Gets or sets the spice level (0-3)
    /// </summary>
    public int SpiceLevel { get; set; }

    /// <summary>
    /// Gets or sets whether the item is featured
    /// </summary>
    public bool IsFeatured { get; set; }

    /// <summary>
    /// Gets or sets the sort order
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets the allergens list
    /// </summary>
    public List<string> Allergens { get; set; } = new();

    /// <summary>
    /// Gets or sets the dietary tags list
    /// </summary>
    public List<string> DietaryTags { get; set; } = new();

    /// <summary>
    /// Gets or sets the price variants
    /// </summary>
    public List<PriceVariantDto> PriceVariants { get; set; } = new();
}
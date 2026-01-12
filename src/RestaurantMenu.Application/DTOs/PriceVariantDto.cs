namespace RestaurantMenu.Application.DTOs;

/// <summary>
/// Data transfer object for menu item price variant information
/// </summary>
public class PriceVariantDto
{
    /// <summary>
    /// Gets or sets the price variant ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the variant name (e.g., "Small", "Large")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the price for this variant
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the sort order
    /// </summary>
    public int SortOrder { get; set; }
}
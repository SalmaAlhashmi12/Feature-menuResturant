namespace RestaurantMenu.Application.DTOs;

/// <summary>
/// Data transfer object for restaurant information
/// </summary>
public class RestaurantDto
{
    /// <summary>
    /// Gets or sets the restaurant ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the restaurant name
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the restaurant tagline
    /// </summary>
    public string? Tagline { get; set; }

    /// <summary>
    /// Gets or sets the restaurant address
    /// </summary>
    public string? Address { get; set; }

    /// <summary>
    /// Gets or sets the restaurant phone number
    /// </summary>
    public string? Phone { get; set; }

    /// <summary>
    /// Gets or sets the restaurant operating hours
    /// </summary>
    public string? Hours { get; set; }

    /// <summary>
    /// Gets or sets the restaurant website URL
    /// </summary>
    public string? Website { get; set; }

    /// <summary>
    /// Gets or sets the Instagram handle
    /// </summary>
    public string? Instagram { get; set; }

    /// <summary>
    /// Gets or sets the Facebook page
    /// </summary>
    public string? Facebook { get; set; }

    /// <summary>
    /// Gets or sets the list of categories
    /// </summary>
    public List<CategoryDto> Categories { get; set; } = new();
}
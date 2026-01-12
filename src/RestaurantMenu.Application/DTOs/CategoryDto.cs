namespace RestaurantMenu.Application.DTOs;

/// <summary>
/// Data transfer object for menu category information
/// </summary>
public class CategoryDto
{
    /// <summary>
    /// Gets or sets the category ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Gets or sets the category title
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the category description
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the sort order
    /// </summary>
    public int SortOrder { get; set; }

    /// <summary>
    /// Gets or sets the list of menu items
    /// </summary>
    public List<MenuItemDto> Items { get; set; } = new();
}
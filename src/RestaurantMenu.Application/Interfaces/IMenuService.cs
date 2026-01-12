using RestaurantMenu.Application.DTOs;

namespace RestaurantMenu.Application.Interfaces;

/// <summary>
/// Interface for menu-related operations
/// </summary>
public interface IMenuService
{
    /// <summary>
    /// Gets the restaurant information with all categories and menu items
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>The restaurant information</returns>
    Task<RestaurantDto?> GetRestaurantMenuAsync(int? restaurantId = null);

    /// <summary>
    /// Gets all available categories for a restaurant
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of categories</returns>
    Task<List<CategoryDto>> GetCategoriesAsync(int? restaurantId = null);

    /// <summary>
    /// Gets menu items by category
    /// </summary>
    /// <param name="categoryId">The category ID</param>
    /// <returns>List of menu items</returns>
    Task<List<MenuItemDto>> GetMenuItemsByCategoryAsync(int categoryId);

    /// <summary>
    /// Gets a specific menu item by ID
    /// </summary>
    /// <param name="itemId">The menu item ID</param>
    /// <returns>The menu item details</returns>
    Task<MenuItemDto?> GetMenuItemAsync(int itemId);

    /// <summary>
    /// Searches menu items by name or description
    /// </summary>
    /// <param name="searchTerm">The search term</param>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of matching menu items</returns>
    Task<List<MenuItemDto>> SearchMenuItemsAsync(string searchTerm, int? restaurantId = null);

    /// <summary>
    /// Gets menu items filtered by dietary preferences
    /// </summary>
    /// <param name="dietaryFilters">List of dietary filters (e.g., "vegan", "vegetarian", "gluten-free", "spicy")</param>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of filtered menu items</returns>
    Task<List<MenuItemDto>> GetMenuItemsByDietaryFiltersAsync(List<string> dietaryFilters, int? restaurantId = null);

    /// <summary>
    /// Gets featured menu items
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of featured menu items</returns>
    Task<List<MenuItemDto>> GetFeaturedMenuItemsAsync(int? restaurantId = null);
}
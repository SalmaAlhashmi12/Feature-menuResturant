using Microsoft.AspNetCore.Mvc;
using RestaurantMenu.Application.Interfaces;

namespace RestaurantMenu.Web.Controllers;

/// <summary>
/// API controller for menu operations
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;

    /// <summary>
    /// Initializes a new instance of the MenuController class
    /// </summary>
    /// <param name="menuService">The menu service</param>
    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// Gets the complete restaurant menu
    /// </summary>
    /// <param name="restaurantId">Optional restaurant ID</param>
    /// <returns>Restaurant menu data</returns>
    [HttpGet("restaurant")]
    public async Task<IActionResult> GetRestaurantMenu(int? restaurantId = null)
    {
        try
        {
            var restaurant = await _menuService.GetRestaurantMenuAsync(restaurantId);
            if (restaurant == null)
            {
                return NotFound(new { success = false, message = "Restaurant not found" });
            }
            return Ok(restaurant);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving the menu" });
        }
    }

    /// <summary>
    /// Gets all categories for a restaurant
    /// </summary>
    /// <param name="restaurantId">Optional restaurant ID</param>
    /// <returns>List of categories</returns>
    [HttpGet("categories")]
    public async Task<IActionResult> GetCategories(int? restaurantId = null)
    {
        try
        {
            var categories = await _menuService.GetCategoriesAsync(restaurantId);
            return Ok(categories);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving categories" });
        }
    }

    /// <summary>
    /// Gets menu items by category
    /// </summary>
    /// <param name="categoryId">The category ID</param>
    /// <returns>List of menu items</returns>
    [HttpGet("categories/{categoryId}/items")]
    public async Task<IActionResult> GetMenuItemsByCategory(int categoryId)
    {
        try
        {
            var items = await _menuService.GetMenuItemsByCategoryAsync(categoryId);
            return Ok(items);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving menu items" });
        }
    }

    /// <summary>
    /// Gets a specific menu item
    /// </summary>
    /// <param name="itemId">The menu item ID</param>
    /// <returns>Menu item details</returns>
    [HttpGet("items/{itemId}")]
    public async Task<IActionResult> GetMenuItem(int itemId)
    {
        try
        {
            var item = await _menuService.GetMenuItemAsync(itemId);
            if (item == null)
            {
                return NotFound(new { success = false, message = "Menu item not found" });
            }
            return Ok(item);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving the menu item" });
        }
    }

    /// <summary>
    /// Searches menu items
    /// </summary>
    /// <param name="q">Search query</param>
    /// <param name="restaurantId">Optional restaurant ID</param>
    /// <returns>List of matching menu items</returns>
    [HttpGet("search")]
    public async Task<IActionResult> SearchMenuItems([FromQuery] string q, [FromQuery] int? restaurantId = null)
    {
        try
        {
            var items = await _menuService.SearchMenuItemsAsync(q, restaurantId);
            return Ok(items);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while searching menu items" });
        }
    }

    /// <summary>
    /// Gets menu items filtered by dietary preferences
    /// </summary>
    /// <param name="filters">Comma-separated dietary filters</param>
    /// <param name="restaurantId">Optional restaurant ID</param>
    /// <returns>List of filtered menu items</returns>
    [HttpGet("filter")]
    public async Task<IActionResult> GetMenuItemsByDietaryFilters([FromQuery] string filters, [FromQuery] int? restaurantId = null)
    {
        try
        {
            var filterList = string.IsNullOrWhiteSpace(filters) 
                ? new List<string>() 
                : filters.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
            
            var items = await _menuService.GetMenuItemsByDietaryFiltersAsync(filterList, restaurantId);
            return Ok(items);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while filtering menu items" });
        }
    }

    /// <summary>
    /// Gets featured menu items
    /// </summary>
    /// <param name="restaurantId">Optional restaurant ID</param>
    /// <returns>List of featured menu items</returns>
    [HttpGet("featured")]
    public async Task<IActionResult> GetFeaturedMenuItems(int? restaurantId = null)
    {
        try
        {
            var items = await _menuService.GetFeaturedMenuItemsAsync(restaurantId);
            return Ok(items);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { success = false, message = "An error occurred while retrieving featured items" });
        }
    }
}
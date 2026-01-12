using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Application.DTOs;
using RestaurantMenu.Application.Interfaces;
using RestaurantMenu.Infrastructure.Data;
using System.Text.Json;

namespace RestaurantMenu.Application.Services;

/// <summary>
/// Service for menu-related operations
/// </summary>
public class MenuService : IMenuService
{
    private readonly RestaurantMenuDbContext _context;

    /// <summary>
    /// Initializes a new instance of the MenuService class
    /// </summary>
    /// <param name="context">The database context</param>
    public MenuService(RestaurantMenuDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Gets the restaurant information with all categories and menu items
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>The restaurant information</returns>
    public async Task<RestaurantDto?> GetRestaurantMenuAsync(int? restaurantId = null)
    {
        var query = _context.Restaurants
            .Include(r => r.Categories.Where(c => c.IsAvailable))
                .ThenInclude(c => c.MenuItems.Where(m => m.IsAvailable))
                    .ThenInclude(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Where(r => r.IsActive);

        var restaurant = restaurantId.HasValue
            ? await query.FirstOrDefaultAsync(r => r.Id == restaurantId.Value)
            : await query.FirstOrDefaultAsync();

        if (restaurant == null)
            return null;

        return new RestaurantDto
        {
            Id = restaurant.Id,
            Name = restaurant.Name,
            Tagline = restaurant.Tagline,
            Address = restaurant.Address,
            Phone = restaurant.Phone,
            Hours = restaurant.Hours,
            Website = restaurant.Website,
            Instagram = restaurant.Instagram,
            Facebook = restaurant.Facebook,
            Categories = restaurant.Categories
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    SortOrder = c.SortOrder,
                    Items = c.MenuItems
                        .OrderBy(m => m.SortOrder)
                        .Select(m => MapToMenuItemDto(m))
                        .ToList()
                })
                .ToList()
        };
    }

    /// <summary>
    /// Gets all available categories for a restaurant
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of categories</returns>
    public async Task<List<CategoryDto>> GetCategoriesAsync(int? restaurantId = null)
    {
        var query = _context.Categories
            .Include(c => c.MenuItems.Where(m => m.IsAvailable))
                .ThenInclude(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Where(c => c.IsAvailable);

        if (restaurantId.HasValue)
        {
            query = query.Where(c => c.RestaurantId == restaurantId.Value);
        }
        else
        {
            // Get categories for the first active restaurant
            var firstRestaurantId = await _context.Restaurants
                .Where(r => r.IsActive)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            if (firstRestaurantId == 0)
                return new List<CategoryDto>();

            query = query.Where(c => c.RestaurantId == firstRestaurantId);
        }

        var categories = await query
            .OrderBy(c => c.SortOrder)
            .ToListAsync();

        return categories.Select(c => new CategoryDto
        {
            Id = c.Id,
            Title = c.Title,
            Description = c.Description,
            SortOrder = c.SortOrder,
            Items = c.MenuItems
                .OrderBy(m => m.SortOrder)
                .Select(m => MapToMenuItemDto(m))
                .ToList()
        }).ToList();
    }

    /// <summary>
    /// Gets menu items by category
    /// </summary>
    /// <param name="categoryId">The category ID</param>
    /// <returns>List of menu items</returns>
    public async Task<List<MenuItemDto>> GetMenuItemsByCategoryAsync(int categoryId)
    {
        var menuItems = await _context.MenuItems
            .Include(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Where(m => m.CategoryId == categoryId && m.IsAvailable)
            .OrderBy(m => m.SortOrder)
            .ToListAsync();

        return menuItems.Select(m => MapToMenuItemDto(m)).ToList();
    }

    /// <summary>
    /// Gets a specific menu item by ID
    /// </summary>
    /// <param name="itemId">The menu item ID</param>
    /// <returns>The menu item details</returns>
    public async Task<MenuItemDto?> GetMenuItemAsync(int itemId)
    {
        var menuItem = await _context.MenuItems
            .Include(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .FirstOrDefaultAsync(m => m.Id == itemId && m.IsAvailable);

        return menuItem != null ? MapToMenuItemDto(menuItem) : null;
    }

    /// <summary>
    /// Searches menu items by name or description
    /// </summary>
    /// <param name="searchTerm">The search term</param>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of matching menu items</returns>
    public async Task<List<MenuItemDto>> SearchMenuItemsAsync(string searchTerm, int? restaurantId = null)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
            return new List<MenuItemDto>();

        var query = _context.MenuItems
            .Include(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Include(m => m.Category)
            .Where(m => m.IsAvailable && m.Category.IsAvailable);

        if (restaurantId.HasValue)
        {
            query = query.Where(m => m.Category.RestaurantId == restaurantId.Value);
        }
        else
        {
            // Search in the first active restaurant
            var firstRestaurantId = await _context.Restaurants
                .Where(r => r.IsActive)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            if (firstRestaurantId == 0)
                return new List<MenuItemDto>();

            query = query.Where(m => m.Category.RestaurantId == firstRestaurantId);
        }

        var searchTermLower = searchTerm.ToLower();
        var menuItems = await query
            .Where(m => m.Name.ToLower().Contains(searchTermLower) || 
                       m.Description.ToLower().Contains(searchTermLower))
            .OrderBy(m => m.Category.SortOrder)
            .ThenBy(m => m.SortOrder)
            .ToListAsync();

        return menuItems.Select(m => MapToMenuItemDto(m)).ToList();
    }

    /// <summary>
    /// Gets menu items filtered by dietary preferences
    /// </summary>
    /// <param name="dietaryFilters">List of dietary filters (e.g., "vegan", "vegetarian", "gluten-free", "spicy")</param>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of filtered menu items</returns>
    public async Task<List<MenuItemDto>> GetMenuItemsByDietaryFiltersAsync(List<string> dietaryFilters, int? restaurantId = null)
    {
        if (dietaryFilters == null || !dietaryFilters.Any())
            return new List<MenuItemDto>();

        var query = _context.MenuItems
            .Include(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Include(m => m.Category)
            .Where(m => m.IsAvailable && m.Category.IsAvailable);

        if (restaurantId.HasValue)
        {
            query = query.Where(m => m.Category.RestaurantId == restaurantId.Value);
        }
        else
        {
            // Filter in the first active restaurant
            var firstRestaurantId = await _context.Restaurants
                .Where(r => r.IsActive)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            if (firstRestaurantId == 0)
                return new List<MenuItemDto>();

            query = query.Where(m => m.Category.RestaurantId == firstRestaurantId);
        }

        var menuItems = await query
            .OrderBy(m => m.Category.SortOrder)
            .ThenBy(m => m.SortOrder)
            .ToListAsync();

        // Filter by dietary preferences
        var filteredItems = menuItems.Where(m => MatchesDietaryFilters(m, dietaryFilters)).ToList();

        return filteredItems.Select(m => MapToMenuItemDto(m)).ToList();
    }

    /// <summary>
    /// Gets featured menu items
    /// </summary>
    /// <param name="restaurantId">The restaurant ID (optional, defaults to first restaurant)</param>
    /// <returns>List of featured menu items</returns>
    public async Task<List<MenuItemDto>> GetFeaturedMenuItemsAsync(int? restaurantId = null)
    {
        var query = _context.MenuItems
            .Include(m => m.PriceVariants.Where(pv => pv.IsAvailable))
            .Include(m => m.Category)
            .Where(m => m.IsAvailable && m.Category.IsAvailable && m.IsFeatured);

        if (restaurantId.HasValue)
        {
            query = query.Where(m => m.Category.RestaurantId == restaurantId.Value);
        }
        else
        {
            // Get featured items from the first active restaurant
            var firstRestaurantId = await _context.Restaurants
                .Where(r => r.IsActive)
                .Select(r => r.Id)
                .FirstOrDefaultAsync();

            if (firstRestaurantId == 0)
                return new List<MenuItemDto>();

            query = query.Where(m => m.Category.RestaurantId == firstRestaurantId);
        }

        var menuItems = await query
            .OrderBy(m => m.Category.SortOrder)
            .ThenBy(m => m.SortOrder)
            .ToListAsync();

        return menuItems.Select(m => MapToMenuItemDto(m)).ToList();
    }

    /// <summary>
    /// Maps a MenuItem entity to MenuItemDto
    /// </summary>
    /// <param name="menuItem">The menu item entity</param>
    /// <returns>The menu item DTO</returns>
    private static MenuItemDto MapToMenuItemDto(Domain.Entities.MenuItem menuItem)
    {
        return new MenuItemDto
        {
            Id = menuItem.Id,
            Name = menuItem.Name,
            Description = menuItem.Description,
            Price = menuItem.Price,
            ImageUrl = menuItem.ImageUrl,
            SpiceLevel = menuItem.SpiceLevel,
            IsFeatured = menuItem.IsFeatured,
            SortOrder = menuItem.SortOrder,
            Allergens = ParseJsonArray(menuItem.Allergens),
            DietaryTags = ParseJsonArray(menuItem.DietaryTags),
            PriceVariants = menuItem.PriceVariants
                .OrderBy(pv => pv.SortOrder)
                .Select(pv => new PriceVariantDto
                {
                    Id = pv.Id,
                    Name = pv.Name,
                    Price = pv.Price,
                    SortOrder = pv.SortOrder
                })
                .ToList()
        };
    }

    /// <summary>
    /// Parses a JSON array string to a list of strings
    /// </summary>
    /// <param name="jsonArray">The JSON array string</param>
    /// <returns>List of strings</returns>
    private static List<string> ParseJsonArray(string? jsonArray)
    {
        if (string.IsNullOrWhiteSpace(jsonArray))
            return new List<string>();

        try
        {
            return JsonSerializer.Deserialize<List<string>>(jsonArray) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    /// <summary>
    /// Checks if a menu item matches the dietary filters
    /// </summary>
    /// <param name="menuItem">The menu item</param>
    /// <param name="dietaryFilters">The dietary filters</param>
    /// <returns>True if the item matches all filters</returns>
    private static bool MatchesDietaryFilters(Domain.Entities.MenuItem menuItem, List<string> dietaryFilters)
    {
        var dietaryTags = ParseJsonArray(menuItem.DietaryTags);
        var dietaryTagsLower = dietaryTags.Select(tag => tag.ToLower()).ToList();

        foreach (var filter in dietaryFilters.Select(f => f.ToLower()))
        {
            switch (filter)
            {
                case "vegan":
                    if (!dietaryTagsLower.Contains("vg"))
                        return false;
                    break;
                case "vegetarian":
                    if (!dietaryTagsLower.Contains("v") && !dietaryTagsLower.Contains("vg"))
                        return false;
                    break;
                case "gluten-free":
                    if (!dietaryTagsLower.Contains("gf"))
                        return false;
                    break;
                case "spicy":
                    if (menuItem.SpiceLevel == 0)
                        return false;
                    break;
            }
        }

        return true;
    }
}
using Microsoft.EntityFrameworkCore;
using RestaurantMenu.Domain.Entities;
using System.Text.Json;

namespace RestaurantMenu.Infrastructure.Data;

/// <summary>
/// Service for seeding initial data into the database
/// </summary>
public class DataSeeder
{
    private readonly RestaurantMenuDbContext _context;

    /// <summary>
    /// Initializes a new instance of the DataSeeder class
    /// </summary>
    /// <param name="context">The database context</param>
    public DataSeeder(RestaurantMenuDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Seeds the database with sample menu data
    /// </summary>
    public async Task SeedAsync()
    {
        // Check if data already exists
        if (await _context.Restaurants.AnyAsync())
        {
            return; // Data already seeded
        }

        // Create restaurant
        var restaurant = new Restaurant
        {
            Name = "Menu Muse",
            Tagline = "Artisan dining experience",
            Address = "123 Culinary Street, Foodie District, FC 12345",
            Phone = "(555) 123-4567",
            Hours = "Mon-Thu: 5:00 PM - 10:00 PM, Fri-Sat: 5:00 PM - 11:00 PM, Sun: 4:00 PM - 9:00 PM",
            Website = "https://menumuse.com",
            Instagram = "@menumuse",
            Facebook = "MenuMuseRestaurant",
            IsActive = true,
            IsDeleted = false
        };

        _context.Restaurants.Add(restaurant);
        await _context.SaveChangesAsync();

        // Create categories and menu items
        await SeedAppetizers(restaurant.Id);
        await SeedSaladsAndSoups(restaurant.Id);
        await SeedMainCourses(restaurant.Id);
        await SeedDesserts(restaurant.Id);
        await SeedBeverages(restaurant.Id);

        await _context.SaveChangesAsync();
    }

    private async Task SeedAppetizers(int restaurantId)
    {
        var category = new Category
        {
            Title = "Appetizers",
            Description = "Start your culinary journey",
            SortOrder = 1,
            IsAvailable = true,
            IsDeleted = false,
            RestaurantId = restaurantId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var menuItems = new[]
        {
            new MenuItem
            {
                Name = "Truffle Arancini",
                Description = "Crispy risotto balls filled with wild mushrooms and truffle oil, served with roasted garlic aioli",
                Price = 16,
                ImageUrl = "https://images.unsplash.com/photo-1565299624946-b28f40a0ca4b?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = true,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 1,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "gluten", "dairy" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V" })
            },
            new MenuItem
            {
                Name = "Burrata Toast",
                Description = "Grilled sourdough topped with creamy burrata, heirloom tomatoes, basil oil, and aged balsamic",
                Price = 18,
                ImageUrl = "https://images.unsplash.com/photo-1571091718767-18b5b1457add?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 2,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "gluten", "dairy" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V" })
            },
            new MenuItem
            {
                Name = "Spiced Cauliflower",
                Description = "Roasted cauliflower with harissa, tahini drizzle, pomegranate seeds, and fresh herbs",
                Price = 14,
                ImageUrl = "https://images.unsplash.com/photo-1585032226651-759b368d7246?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 2,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 3,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "sesame" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG", "GF" })
            }
        };

        _context.MenuItems.AddRange(menuItems);
        await _context.SaveChangesAsync();

        // Add price variants for Fresh Oysters
        var oysters = new MenuItem
        {
            Name = "Fresh Oysters",
            Description = "Half dozen fresh oysters with classic mignonette and cocktail sauce",
            Price = 24, // Base price for half dozen
            ImageUrl = "https://images.unsplash.com/photo-1606756790138-261d2b21cd75?w=400&h=200&fit=crop&crop=center",
            SpiceLevel = 0,
            IsFeatured = false,
            IsAvailable = true,
            IsDeleted = false,
            SortOrder = 4,
            CategoryId = category.Id,
            Allergens = JsonSerializer.Serialize(new[] { "shellfish" }),
            DietaryTags = JsonSerializer.Serialize(new[] { "GF" })
        };

        _context.MenuItems.Add(oysters);
        await _context.SaveChangesAsync();

        var oystersVariants = new[]
        {
            new MenuItemPriceVariant
            {
                Name = "Half Dozen",
                Price = 24,
                SortOrder = 1,
                IsAvailable = true,
                MenuItemId = oysters.Id
            },
            new MenuItemPriceVariant
            {
                Name = "Dozen",
                Price = 42,
                SortOrder = 2,
                IsAvailable = true,
                MenuItemId = oysters.Id
            }
        };

        _context.MenuItemPriceVariants.AddRange(oystersVariants);
    }

    private async Task SeedSaladsAndSoups(int restaurantId)
    {
        var category = new Category
        {
            Title = "Salads & Soups",
            Description = "Fresh and nourishing",
            SortOrder = 2,
            IsAvailable = true,
            IsDeleted = false,
            RestaurantId = restaurantId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var menuItems = new[]
        {
            new MenuItem
            {
                Name = "Kale Caesar",
                Description = "Massaged kale, house-made croutons, aged parmesan, and our signature caesar dressing",
                Price = 16,
                ImageUrl = "https://images.unsplash.com/photo-1512621776951-a57141f2eefd?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 1,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "gluten", "dairy", "eggs" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V" })
            },
            new MenuItem
            {
                Name = "Mediterranean Quinoa Bowl",
                Description = "Tri-color quinoa, roasted vegetables, chickpeas, feta, olives, and lemon-herb vinaigrette",
                Price = 18,
                ImageUrl = "https://images.unsplash.com/photo-1546793665-c74683f339c1?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 2,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "dairy" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V", "GF" })
            },
            new MenuItem
            {
                Name = "Butternut Squash Soup",
                Description = "Roasted butternut squash with coconut milk, ginger, and toasted pumpkin seeds",
                Price = 12,
                ImageUrl = "https://images.unsplash.com/photo-1476718406336-bb5a9690ee2a?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 1,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 3,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new string[0]),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG", "GF" })
            }
        };

        _context.MenuItems.AddRange(menuItems);
    }

    private async Task SeedMainCourses(int restaurantId)
    {
        var category = new Category
        {
            Title = "Main Courses",
            Description = "Signature dishes crafted with care",
            SortOrder = 3,
            IsAvailable = true,
            IsDeleted = false,
            RestaurantId = restaurantId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var menuItems = new[]
        {
            new MenuItem
            {
                Name = "Duck Confit",
                Description = "Slow-cooked duck leg with cherry gastrique, roasted fingerling potatoes, and seasonal vegetables",
                Price = 32,
                ImageUrl = "https://images.unsplash.com/photo-1544025162-d76694265947?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = true,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 1,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new string[0]),
                DietaryTags = JsonSerializer.Serialize(new[] { "GF" })
            },
            new MenuItem
            {
                Name = "Miso Glazed Salmon",
                Description = "Atlantic salmon with miso glaze, forbidden black rice, and stir-fried bok choy",
                Price = 28,
                ImageUrl = "https://images.unsplash.com/photo-1467003909585-2f8a72700288?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 1,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 2,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "fish", "soy" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "GF" })
            },
            new MenuItem
            {
                Name = "Wild Mushroom Risotto",
                Description = "Creamy arborio rice with seasonal wild mushrooms, truffle oil, and aged parmesan",
                Price = 24,
                ImageUrl = "https://images.unsplash.com/photo-1476124369491-e7addf5db371?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 3,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "dairy" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V", "GF" })
            },
            new MenuItem
            {
                Name = "Eggplant Moussaka",
                Description = "Layers of roasted eggplant, lentil ragù, and cashew béchamel, baked to golden perfection",
                Price = 22,
                ImageUrl = "https://images.unsplash.com/photo-1565299507177-b0ac66763828?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 1,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 4,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "nuts" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG" })
            },
            new MenuItem
            {
                Name = "Spicy Miso Ramen",
                Description = "Rich miso broth with house-made noodles, soft-boiled egg, pork belly, and chili oil",
                Price = 19,
                ImageUrl = "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 3,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 5,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "gluten", "eggs", "soy" }),
                DietaryTags = JsonSerializer.Serialize(new string[0])
            }
        };

        _context.MenuItems.AddRange(menuItems);
        await _context.SaveChangesAsync();

        // Add Dry-Aged Ribeye with price variants
        var ribeye = new MenuItem
        {
            Name = "Dry-Aged Ribeye",
            Description = "28-day dry-aged ribeye with herb butter, roasted bone marrow, and crispy potatoes",
            Price = 48, // Base price for 12oz
            ImageUrl = "https://images.unsplash.com/photo-1546833999-b9f581a1996d?w=400&h=200&fit=crop&crop=center",
            SpiceLevel = 0,
            IsFeatured = false,
            IsAvailable = true,
            IsDeleted = false,
            SortOrder = 6,
            CategoryId = category.Id,
            Allergens = JsonSerializer.Serialize(new[] { "dairy" }),
            DietaryTags = JsonSerializer.Serialize(new[] { "GF" })
        };

        _context.MenuItems.Add(ribeye);
        await _context.SaveChangesAsync();

        var ribeyeVariants = new[]
        {
            new MenuItemPriceVariant
            {
                Name = "12oz",
                Price = 48,
                SortOrder = 1,
                IsAvailable = true,
                MenuItemId = ribeye.Id
            },
            new MenuItemPriceVariant
            {
                Name = "16oz",
                Price = 58,
                SortOrder = 2,
                IsAvailable = true,
                MenuItemId = ribeye.Id
            }
        };

        _context.MenuItemPriceVariants.AddRange(ribeyeVariants);
    }

    private async Task SeedDesserts(int restaurantId)
    {
        var category = new Category
        {
            Title = "Desserts",
            Description = "Sweet endings to remember",
            SortOrder = 4,
            IsAvailable = true,
            IsDeleted = false,
            RestaurantId = restaurantId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var menuItems = new[]
        {
            new MenuItem
            {
                Name = "Dark Chocolate Tart",
                Description = "Rich dark chocolate ganache in a hazelnut crust, served with vanilla bean ice cream",
                Price = 14,
                ImageUrl = "https://images.unsplash.com/photo-1578985545062-69928b1d9587?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 1,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "gluten", "dairy", "eggs", "nuts" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V" })
            },
            new MenuItem
            {
                Name = "Lemon Panna Cotta",
                Description = "Silky lemon panna cotta with berry compote and shortbread crumble",
                Price = 12,
                ImageUrl = "https://images.unsplash.com/photo-1488477181946-6428a0291777?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 2,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "dairy", "eggs" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "V", "GF" })
            },
            new MenuItem
            {
                Name = "Vegan Cheesecake",
                Description = "Cashew-based cheesecake with graham crust and seasonal fruit topping",
                Price = 13,
                ImageUrl = "https://images.unsplash.com/photo-1533134242443-d4fd215305ad?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 3,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new[] { "nuts", "gluten" }),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG" })
            }
        };

        _context.MenuItems.AddRange(menuItems);
    }

    private async Task SeedBeverages(int restaurantId)
    {
        var category = new Category
        {
            Title = "Beverages",
            Description = "Curated drinks to complement your meal",
            SortOrder = 5,
            IsAvailable = true,
            IsDeleted = false,
            RestaurantId = restaurantId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        var menuItems = new[]
        {
            new MenuItem
            {
                Name = "Artisan Coffee",
                Description = "Single-origin coffee beans, expertly roasted and brewed to perfection",
                Price = 5,
                ImageUrl = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 1,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new string[0]),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG" })
            },
            new MenuItem
            {
                Name = "Herbal Tea Selection",
                Description = "Organic herbal teas including chamomile, peppermint, and seasonal blends",
                Price = 4,
                ImageUrl = "https://images.unsplash.com/photo-1544787219-7f47ccb76574?w=400&h=200&fit=crop&crop=center",
                SpiceLevel = 0,
                IsFeatured = false,
                IsAvailable = true,
                IsDeleted = false,
                SortOrder = 2,
                CategoryId = category.Id,
                Allergens = JsonSerializer.Serialize(new string[0]),
                DietaryTags = JsonSerializer.Serialize(new[] { "VG", "GF" })
            }
        };

        _context.MenuItems.AddRange(menuItems);
        await _context.SaveChangesAsync();

        // Add beverages with price variants
        var cocktails = new MenuItem
        {
            Name = "Craft Cocktails",
            Description = "House-crafted cocktails featuring premium spirits and fresh ingredients",
            Price = 14, // Base price for classic
            ImageUrl = "https://images.unsplash.com/photo-1514362545857-3bc16c4c7d1b?w=400&h=200&fit=crop&crop=center",
            SpiceLevel = 0,
            IsFeatured = false,
            IsAvailable = true,
            IsDeleted = false,
            SortOrder = 3,
            CategoryId = category.Id,
            Allergens = JsonSerializer.Serialize(new string[0]),
            DietaryTags = JsonSerializer.Serialize(new string[0])
        };

        _context.MenuItems.Add(cocktails);
        await _context.SaveChangesAsync();

        var cocktailVariants = new[]
        {
            new MenuItemPriceVariant
            {
                Name = "Classic",
                Price = 14,
                SortOrder = 1,
                IsAvailable = true,
                MenuItemId = cocktails.Id
            },
            new MenuItemPriceVariant
            {
                Name = "Premium",
                Price = 18,
                SortOrder = 2,
                IsAvailable = true,
                MenuItemId = cocktails.Id
            },
            new MenuItemPriceVariant
            {
                Name = "Signature",
                Price = 16,
                SortOrder = 3,
                IsAvailable = true,
                MenuItemId = cocktails.Id
            }
        };

        _context.MenuItemPriceVariants.AddRange(cocktailVariants);

        var wine = new MenuItem
        {
            Name = "Wine Selection",
            Description = "Curated wines from around the world, available by glass or bottle",
            Price = 12, // Base price for glass
            ImageUrl = "https://images.unsplash.com/photo-1510812431401-41d2bd2722f3?w=400&h=200&fit=crop&crop=center",
            SpiceLevel = 0,
            IsFeatured = false,
            IsAvailable = true,
            IsDeleted = false,
            SortOrder = 4,
            CategoryId = category.Id,
            Allergens = JsonSerializer.Serialize(new string[0]),
            DietaryTags = JsonSerializer.Serialize(new string[0])
        };

        _context.MenuItems.Add(wine);
        await _context.SaveChangesAsync();

        var wineVariants = new[]
        {
            new MenuItemPriceVariant
            {
                Name = "Glass",
                Price = 12,
                SortOrder = 1,
                IsAvailable = true,
                MenuItemId = wine.Id
            },
            new MenuItemPriceVariant
            {
                Name = "Bottle",
                Price = 45,
                SortOrder = 2,
                IsAvailable = true,
                MenuItemId = wine.Id
            }
        };

        _context.MenuItemPriceVariants.AddRange(wineVariants);
    }
}
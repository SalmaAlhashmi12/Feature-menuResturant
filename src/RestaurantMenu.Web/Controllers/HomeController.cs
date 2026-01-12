using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RestaurantMenu.Application.Interfaces;
using RestaurantMenu.Web.Models;

namespace RestaurantMenu.Web.Controllers;

/// <summary>
/// Home controller for the restaurant menu website
/// </summary>
public class HomeController : Controller
{
    private readonly IMenuService _menuService;

    /// <summary>
    /// Initializes a new instance of the HomeController class
    /// </summary>
    /// <param name="menuService">The menu service</param>
    public HomeController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    /// <summary>
    /// Displays the home page with the restaurant menu
    /// </summary>
    /// <returns>The home page view</returns>
    public async Task<IActionResult> Index()
    {
        var restaurant = await _menuService.GetRestaurantMenuAsync();
        return View(restaurant);
    }

    /// <summary>
    /// Displays the privacy page
    /// </summary>
    /// <returns>The privacy page view</returns>
    public IActionResult Privacy()
    {
        return View();
    }

    /// <summary>
    /// Displays the error page
    /// </summary>
    /// <returns>The error page view</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

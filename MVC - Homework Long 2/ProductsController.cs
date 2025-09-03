using Microsoft.AspNetCore.Mvc;
using MvcShop.Services;

namespace MvcShop.Controllers;

public sealed class ProductsController(IProductRepository repo) : Controller
{
    public IActionResult Index()
    {
        var items = repo.GetAll()
                        .OrderBy(p => p.Name)
                        .ToList();
        return View(items);
    }

    public IActionResult Category(string name)
    {
        var items = repo.GetAll()
                        .Where(p => p.Category.Equals(name, StringComparison.OrdinalIgnoreCase))
                        .OrderBy(p => p.Name)
                        .ToList();

        if (!items.Any()) return NotFound();

        ViewBag.Category = name;
        return View(items);
    }

    public IActionResult Details(int id)
    {
        var product = repo.GetById(id);
        if (product is null) return NotFound();
        return View(product);
    }
}

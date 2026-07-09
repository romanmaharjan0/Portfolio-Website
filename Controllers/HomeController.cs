using Microsoft.AspNetCore.Mvc;
using RomanPortfolio.Services;

namespace RomanPortfolio.Controllers;

public class HomeController : Controller
{
    private readonly IPortfolioService _portfolio;

    public HomeController(IPortfolioService portfolio) => _portfolio = portfolio;

    public async Task<IActionResult> Index()
    {
        var model = await _portfolio.BuildViewModelAsync();
        return View(model);
    }

    public IActionResult Error() => View();
}

using GymManagement.Models;
using GymManagement.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class PlansController : Controller
{
    private readonly IGenericRepository<Plan> _plans;
    public PlansController(IGenericRepository<Plan> plans) => _plans = plans;

    public IActionResult Index() => View(_plans.GetAll());
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Plan plan)
    {
        if (!ModelState.IsValid) return View(plan);
        _plans.Add(plan);
        _plans.Save();
        return RedirectToAction(nameof(Index));
    }
}

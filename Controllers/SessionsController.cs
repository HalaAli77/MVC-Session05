using GymManagement.Models;
using GymManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers;

public class SessionsController : Controller
{
    private readonly ISessionRepository _sessions;
    private readonly IGenericRepository<Trainer> _trainers;

    public SessionsController(ISessionRepository sessions, IGenericRepository<Trainer> trainers)
    {
        _sessions = sessions;
        _trainers = trainers;
    }

    public IActionResult Index() => View(_sessions.GetAllWithTrainer());

    public IActionResult Details(int id)
    {
        var item = _sessions.GetByIdWithTrainer(id);
        return item == null ? NotFound() : View(item);
    }

    public IActionResult Create()
    {
        LoadTrainers();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(GymSession session)
    {
        if (session.StartDate <= DateTime.Now)
            ModelState.AddModelError(nameof(session.StartDate), "Start date must be in the future.");
        if (session.EndDate <= session.StartDate)
            ModelState.AddModelError(nameof(session.EndDate), "End date must be after start date.");
        if (session.Capacity < 1 || session.Capacity > 25)
            ModelState.AddModelError(nameof(session.Capacity), "Capacity must be from 1 to 25.");
        if (_trainers.GetById(session.TrainerId) == null)
            ModelState.AddModelError(nameof(session.TrainerId), "Choose an existing trainer.");

        if (!ModelState.IsValid)
        {
            LoadTrainers();
            return View(session);
        }

        _sessions.Add(session);
        _sessions.Save();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Edit(int id)
    {
        var session = _sessions.GetByIdWithTrainer(id);
        if (session == null) return NotFound();
        if (session.StartDate <= DateTime.Now) return BadRequest("Only upcoming sessions can be edited.");
        LoadTrainers();
        return View(session);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, GymSession session)
    {
        if (id != session.Id) return NotFound();
        if (session.StartDate <= DateTime.Now)
            ModelState.AddModelError(nameof(session.StartDate), "Start date must be in the future.");
        if (session.EndDate <= session.StartDate)
            ModelState.AddModelError(nameof(session.EndDate), "End date must be after start date.");
        if (session.Capacity < 1 || session.Capacity > 25)
            ModelState.AddModelError(nameof(session.Capacity), "Capacity must be from 1 to 25.");
        if (_trainers.GetById(session.TrainerId) == null)
            ModelState.AddModelError(nameof(session.TrainerId), "Choose an existing trainer.");

        if (!ModelState.IsValid)
        {
            LoadTrainers();
            return View(session);
        }

        _sessions.Update(session);
        _sessions.Save();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var session = _sessions.GetById(id);
        if (session == null) return NotFound();
        if (DateTime.Now >= session.StartDate && DateTime.Now <= session.EndDate)
            return BadRequest("Ongoing sessions cannot be deleted.");

        _sessions.Delete(session);
        _sessions.Save();
        return RedirectToAction(nameof(Index));
    }

    private void LoadTrainers()
        => ViewBag.Trainers = new SelectList(_trainers.GetAll(), "Id", "Name");
}

using GymManagement.Models;
using GymManagement.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagement.Controllers;

public class MembershipsController : Controller
{
    private readonly IGenericRepository<Membership> _memberships;
    private readonly IGenericRepository<Member> _members;
    private readonly IGenericRepository<Plan> _plans;

    public MembershipsController(IGenericRepository<Membership> memberships,
        IGenericRepository<Member> members, IGenericRepository<Plan> plans)
    {
        _memberships = memberships;
        _members = members;
        _plans = plans;
    }

    public IActionResult Index()
    {
        var result = _memberships.GetAll().ToList();
        foreach (var membership in result)
        {
            membership.Member = _members.GetById(membership.MemberId);
            membership.Plan = _plans.GetById(membership.PlanId);
        }
        return View(result);
    }

    public IActionResult Create()
    {
        LoadLists();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(int memberId, int planId, DateTime startDate)
    {
        var member = _members.GetById(memberId);
        var plan = _plans.GetById(planId);

        if (member == null || plan == null)
        {
            ModelState.AddModelError("", "Choose a valid member and plan.");
            LoadLists();
            return View();
        }

        var hasActiveMembership = _memberships.GetAll()
            .Any(m => m.MemberId == memberId && m.EndDate > DateTime.Now);

        if (hasActiveMembership)
        {
            ModelState.AddModelError("", "This member already has an active membership.");
            LoadLists();
            return View();
        }

        var membership = new Membership
        {
            MemberId = memberId,
            PlanId = planId,
            StartDate = startDate,
            EndDate = startDate.AddDays(plan.DurationDays)
        };

        _memberships.Add(membership);
        _memberships.Save();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Cancel(int id)
    {
        var membership = _memberships.GetById(id);
        if (membership == null) return NotFound();

        membership.EndDate = DateTime.Now;
        _memberships.Update(membership);
        _memberships.Save();
        return RedirectToAction(nameof(Index));
    }

    private void LoadLists()
    {
        ViewBag.Members = new SelectList(_members.GetAll(), "Id", "Name");
        ViewBag.Plans = new SelectList(_plans.GetAll(), "Id", "Name");
    }
}

using GymManagement.Models;
using GymManagement.Repositories;
using GymManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers;

public class MembersController : Controller
{
    private readonly IGenericRepository<Member> _members;
    private readonly IAttachmentService _attachments;

    public MembersController(IGenericRepository<Member> members, IAttachmentService attachments)
    {
        _members = members;
        _attachments = attachments;
    }

    public IActionResult Index() => View(_members.GetAll());

    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Member member, IFormFile? photoFile)
    {
        if (!ModelState.IsValid) return View(member);

        if (photoFile != null)
        {
            using var stream = photoFile.OpenReadStream();
            member.Photo = await _attachments.UploadAsync(stream, photoFile.FileName, "members",
                HttpContext.RequestAborted);
        }

        _members.Add(member);
        _members.Save();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Picture(string name)
    {
        var result = _attachments.GetFile(name, "members");
        if (result == null) return NotFound();
        return File(result.Value.Stream, result.Value.ContentType);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var member = _members.GetById(id);
        if (member == null) return NotFound();

        if (!string.IsNullOrEmpty(member.Photo))
            _attachments.Delete(member.Photo, "members");

        _members.Delete(member);
        _members.Save();
        return RedirectToAction(nameof(Index));
    }
}

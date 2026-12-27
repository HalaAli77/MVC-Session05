using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Membership
{
    public int Id { get; set; }

    [Required]
    public int MemberId { get; set; }
    public Member? Member { get; set; }

    [Required]
    public int PlanId { get; set; }
    public Plan? Plan { get; set; }

    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; }

    public bool IsActive => EndDate > DateTime.Now;
}

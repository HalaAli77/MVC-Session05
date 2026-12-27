using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Plan
{
    public int Id { get; set; }

    [Required, StringLength(60)]
    public string Name { get; set; } = "";

    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Range(0, 100000)]
    public decimal Price { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}

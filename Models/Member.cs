using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Member
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [Required, StringLength(20)]
    public string Phone { get; set; } = "";

    public string? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}

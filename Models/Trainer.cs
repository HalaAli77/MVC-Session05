using System.ComponentModel.DataAnnotations;

namespace GymManagement.Models;

public class Trainer
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(20)]
    public string? Phone { get; set; }

    public ICollection<GymSession> Sessions { get; set; } = new List<GymSession>();
}

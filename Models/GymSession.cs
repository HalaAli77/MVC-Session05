using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GymManagement.Models;

public class GymSession
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Description { get; set; } = "";

    [Required]
    public int TrainerId { get; set; }
    public Trainer? Trainer { get; set; }

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    [Range(1, 25)]
    public int Capacity { get; set; }

    [NotMapped]
    public string Status
    {
        get
        {
            if (DateTime.Now < StartDate) return "Upcoming";
            if (DateTime.Now <= EndDate) return "Ongoing";
            return "Completed";
        }
    }
}

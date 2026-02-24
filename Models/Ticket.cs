using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_BackendExam.Models;

public class Ticket
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public string Title { get; set; }

    [Required]
    public string Description { get; set; }

    public string Status { get; set; } = "OPEN";

    public string Priority { get; set; } = "MEDIUM";

    [Required]
    public int CreatedBy { get; set; }

    [ForeignKey("CreatedBy")]
    public User CreatedByUser { get; set; }

    public int? AssignedTo { get; set; }

    [ForeignKey("AssignedTo")]
    public User AssignedToUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TicketComment> TicketComments { get; set; }
    public ICollection<TicketStatusLog> TicketStatusLogs { get; set; }
}
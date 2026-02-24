using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ticket_Management_BackendExam.Models;

public class TicketStatusLog
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    public int TicketId { get; set; }

    [ForeignKey("TicketId")]
    public Ticket Ticket { get; set; }

    [Required]
    public string OldStatus { get; set; }

    [Required]
    public string NewStatus { get; set; }

    [Required]
    public int ChangedBy { get; set; }

    [ForeignKey("ChangedBy")]
    public User ChangedByUser { get; set; }

    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}
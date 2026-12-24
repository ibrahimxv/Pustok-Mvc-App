using System.ComponentModel.DataAnnotations;
using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models;

public enum CommentStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public class BookComment : BaseEntity
{
    [Required]
    [StringLength(500)]
    public string Text { get; set; } = null!;

    [Range(1, 5)]
    public int Rate { get; set; } = 5;

    public CommentStatus Status { get; set; } = CommentStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    public string AppUserId { get; set; } = null!;
    public AppUser? AppUser { get; set; }
}

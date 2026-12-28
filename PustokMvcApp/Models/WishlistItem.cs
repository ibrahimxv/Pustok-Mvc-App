using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models;

public class WishlistItem : BaseEntity
{
    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    public string AppUserId { get; set; } = null!;
    public AppUser? AppUser { get; set; }
}


namespace PustokMvcApp.Models;

public class BookTag
{
    public Guid BookId { get; set; }
    public Book Book { get; set; } = new Book();
    public Guid TagId { get; set; }
    public Tag Tag { get; set; } = new Tag();
}

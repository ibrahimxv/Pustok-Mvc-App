using PustokMvcApp.Models;

namespace PustokMvcApp.ViewModels;

public class ShopVm
{
    public List<Book> Books { get; set; } = new();
    public List<Author> Authors { get; set; } = new();
    public List<Tag> Tags { get; set; } = new();

    public string? Search { get; set; }
    public Guid? AuthorId { get; set; }
    public Guid? TagId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }

    public int Page { get; set; } = 1;
    public int TotalPages { get; set; }
    public int TotalCount { get; set; }
}


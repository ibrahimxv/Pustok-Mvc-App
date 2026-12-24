using PustokMvcApp.Models;

namespace PustokMvcApp.ViewModels;

public class DashboardVm
{
    public int BooksCount { get; set; }
    public int AuthorsCount { get; set; }
    public int SlidersCount { get; set; }
    public int TagsCount { get; set; }
    public int UsersCount { get; set; }
    public int InStockBooksCount { get; set; }
    public int FeaturedBooksCount { get; set; }
    public int NewBooksCount { get; set; }
    public List<Book> RecentBooks { get; set; } = new();
    public List<Author> Authors { get; set; } = new();
}


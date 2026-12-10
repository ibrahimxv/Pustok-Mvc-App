using PustokMvcApp.Models;

namespace PustokMvcApp.ViewModels;

public class HomeVm
{
    public List<Slider> Sliders { get; set; } = new ();
    public List<Book> FeaturedBooks { get; set; } = new();
    public List<Book> NewBooks { get; set; } = new();
    public List<Book> DiscountedBooks { get; set; } = new();
}

namespace PustokMvcApp.ViewModels;

public class WishlistItemVm
{
    public Guid BookId { get; set; }
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public bool InStock { get; set; }
}

public class WishlistVm
{
    public List<WishlistItemVm> Items { get; set; } = new();
    public int TotalCount => Items.Count;
}


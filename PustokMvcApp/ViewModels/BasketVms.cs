namespace PustokMvcApp.ViewModels;

public class BasketCookieItemVm
{
    public Guid BookId { get; set; }
    public int Count { get; set; }
}

public class BasketItemVm
{
    public Guid BookId { get; set; }
    public string Name { get; set; } = null!;
    public string? ImageUrl { get; set; }
    public decimal Price { get; set; }
    public int Count { get; set; }
    public decimal SubTotal => Price * Count;
}

public class BasketVm
{
    public List<BasketItemVm> Items { get; set; } = new();
    public int TotalCount => Items.Sum(i => i.Count);
    public decimal TotalPrice => Items.Sum(i => i.SubTotal);
}


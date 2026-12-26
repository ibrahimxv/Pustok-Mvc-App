using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }

    public Guid BookId { get; set; }
    public Book? Book { get; set; }

    public int Count { get; set; }
    public decimal Price { get; set; }
}


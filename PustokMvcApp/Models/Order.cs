using System.ComponentModel.DataAnnotations;
using PustokMvcApp.Models.Common;

namespace PustokMvcApp.Models;

public enum OrderStatus
{
    Pending = 0,
    Accepted = 1,
    Rejected = 2,
    Delivered = 3
}

public class Order : BaseEntity
{
    public string AppUserId { get; set; } = null!;
    public AppUser? AppUser { get; set; }

    [Required]
    [StringLength(50)]
    public string FullName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    [StringLength(25)]
    public string Phone { get; set; } = null!;

    [Required]
    [StringLength(200)]
    public string Address { get; set; } = null!;

    [StringLength(300)]
    public string? Note { get; set; }

    public decimal TotalPrice { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public List<OrderItem>? OrderItems { get; set; }
}


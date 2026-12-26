using System.ComponentModel.DataAnnotations;

namespace PustokMvcApp.ViewModels;

public class CheckoutVm
{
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

    public BasketVm? Basket { get; set; }
}


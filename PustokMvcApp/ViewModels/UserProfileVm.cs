using System.ComponentModel.DataAnnotations;
using PustokMvcApp.Models;

namespace PustokMvcApp.ViewModels;

public class UserProfileVm
{
    [Required]
    [StringLength(50)]
    public string FullName { get; set; } = null!;

    [Required]
    [StringLength(25)]
    public string UserName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [DataType(DataType.Password)]
    public string? CurrentPassword { get; set; }

    [MinLength(6)]
    [DataType(DataType.Password)]
    public string? NewPassword { get; set; }

    [Compare(nameof(NewPassword))]
    [DataType(DataType.Password)]
    public string? ConfirmPassword { get; set; }

    public List<Order> Orders { get; set; } = new();
}


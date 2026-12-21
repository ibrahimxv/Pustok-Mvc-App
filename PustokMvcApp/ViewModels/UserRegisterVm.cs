using System.ComponentModel.DataAnnotations;

namespace PustokMvcApp.ViewModels;

public class UserRegisterVm
{
    [Required]
    [StringLength(maximumLength: 25)]
    [Display(Name = "Username")]
    public string UserName { get; set; } = null!;
    [Required]
    [StringLength(maximumLength:25)]
    [Display(Name = "Fullname")]
    public string FullName { get; set; } = null!;
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
    [Required]
    [MinLength(6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
    [Required]
    [Compare("Password")]
    [DataType(DataType.Password)]
    [MinLength(6)]
    [Display(Name = "Confirm Password")]
    public string RepeatPassword { get; set; } = null!;
}

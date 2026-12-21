using System.ComponentModel.DataAnnotations;

namespace PustokMvcApp.ViewModels;

public class UserLoginVm
{
    [Required]
    [StringLength(maximumLength: 25)]
    [Display(Name = "Username or Email")]
    public string UserNameOrEmail { get; set; } = null!;
    [Required]
    [MinLength(6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;
    [Display(Name = "Remember Me")]
    public bool RememberMe { get; set; }
}

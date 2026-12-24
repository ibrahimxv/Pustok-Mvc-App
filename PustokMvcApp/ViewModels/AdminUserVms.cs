using System.ComponentModel.DataAnnotations;

namespace PustokMvcApp.ViewModels;

public class AdminUserListVm
{
    public string Id { get; set; } = null!;
    public string UserName { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public List<string> Roles { get; set; } = new();
    public bool IsBlocked { get; set; }
}

public class AdminUserCreateVm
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

    [Required]
    [MinLength(6)]
    [DataType(DataType.Password)]
    public string Password { get; set; } = null!;

    [Required]
    public string Role { get; set; } = null!;

    public List<string> AvailableRoles { get; set; } = new();
}

public class AdminUserRoleVm
{
    public string UserId { get; set; } = null!;
    public string? UserName { get; set; }
    public List<string> SelectedRoles { get; set; } = new();
    public List<string> AvailableRoles { get; set; } = new();
}

public class AdminUserChangePasswordVm
{
    public string UserId { get; set; } = null!;
    public string? UserName { get; set; }

    [Required]
    [MinLength(6)]
    [DataType(DataType.Password)]
    public string NewPassword { get; set; } = null!;

    [Required]
    [Compare(nameof(NewPassword))]
    [DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = null!;
}


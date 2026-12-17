using System.ComponentModel.DataAnnotations;

namespace PustokMvcApp.Areas.Manage.Dtos.AdminDtos
{
    public class AdminLoginDto
    {
        [Required]
        public string UserName { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = null!;
    }
}


using System.ComponentModel.DataAnnotations;

namespace UniversityApi.Models.UserDto
{
    public class LoginRequestDto
    {
        [Required, EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}

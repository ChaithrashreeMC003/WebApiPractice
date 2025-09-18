using System.ComponentModel.DataAnnotations;

namespace UniversityApi.Models.UserDto
{
    public class RegisterRequestDto
    {
        [Required, EmailAddress]
        public string Username { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        public List<string> Roles { get; set; } = new();
    }
}

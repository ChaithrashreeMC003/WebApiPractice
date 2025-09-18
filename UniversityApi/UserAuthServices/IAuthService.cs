using UniversityApi.Models.UserDto;

namespace UniversityApi.UserAuthServices
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterRequestDto dto);
        Task<string?> LoginAsync(LoginRequestDto dto);
    }
}

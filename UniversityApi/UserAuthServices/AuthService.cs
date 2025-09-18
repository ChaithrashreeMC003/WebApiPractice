using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using UniversityApi.Data;
using UniversityApi.Models.UserDomain;
using UniversityApi.Models.UserDto;

namespace UniversityApi.UserAuthServices
{
    public class AuthService : IAuthService
    {
        private readonly UniversityAuthDbContext _context;
        private readonly IConfiguration _config;

        public AuthService(UniversityAuthDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        public async Task<bool> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Username == dto.Username))
                return false;

            var user = new User
            {
                Username = dto.Username,
                UserRoles = new List<UserRole>()
            };

            var hasher = new PasswordHasher<User>();
            user.PasswordHash = hasher.HashPassword(user, dto.Password);

            // Debug: print hashed password
            Console.WriteLine($"[DEBUG] Registering user: {user.Username}");
            Console.WriteLine($"[DEBUG] Hashed password: {user.PasswordHash}");

            // Assign roles
            if (dto.Roles != null && dto.Roles.Any())
            {
                var roles = await _context.Roles
                    .Where(r => dto.Roles.Contains(r.Name))
                    .ToListAsync();

                foreach (var role in roles)
                {
                    user.UserRoles.Add(new UserRole
                    {
                        RoleId = role.Id,
                        User = user
                    });
                }
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string?> LoginAsync(LoginRequestDto dto)
        {
            var user = await _context.Users
                .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(u => u.Username == dto.Username);

            if (user == null)
            {
                Console.WriteLine($"[DEBUG] Login failed. User {dto.Username} not found.");
                return null;
            }

            var hasher = new PasswordHasher<User>();
            var result = hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);

            // Debug: print what we are comparing
            Console.WriteLine($"[DEBUG] Login attempt for {dto.Username}");
            Console.WriteLine($"[DEBUG] Stored hash: {user.PasswordHash}");
            Console.WriteLine($"[DEBUG] Password verification result: {result}");

            if (result == PasswordVerificationResult.Failed)
            {
                Console.WriteLine("[DEBUG] Password verification failed.");
                return null;
            }

            // Create JWT
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Username)
            };

            claims.AddRange(user.UserRoles.Select(ur => new Claim(ClaimTypes.Role, ur.Role.Name)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(int.Parse(_config["Jwt:DurationInMinutes"]!)),
                signingCredentials: creds
            );

            Console.WriteLine("[DEBUG] JWT token created successfully.");
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

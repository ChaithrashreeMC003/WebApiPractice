using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NZWalks.Models.DTO;
using NZWalks.Repositories;

namespace NZWalks.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> userManager;
        private readonly ITokenRepository tokenRepository;

        public AuthController(UserManager<IdentityUser> userManager,ITokenRepository TokenRepository)
        {
            this.userManager = userManager;
            tokenRepository = TokenRepository;
        }

        // POST: /api/Auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var identityUser = new IdentityUser
            {
                UserName = registerRequestDto.Username,
                Email = registerRequestDto.Username
            };

            var result = await userManager.CreateAsync(identityUser, registerRequestDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(result.Errors); // <-- show why user creation failed
            }

            if (result.Succeeded)
            {
                if (registerRequestDto.Roles != null && registerRequestDto.Roles.Any())
                {
                    result = await userManager.AddToRolesAsync(identityUser, registerRequestDto.Roles);
                    if (result.Succeeded)
                    {
                        return Ok("User registered Successfully, Login please!");
                    }
                }

            }
            return BadRequest("Something is wrong");
        }
        //Post:api/Auth/Login
        [HttpPost]
        [Route("Logging")]
        public async Task<IActionResult> Logging([FromBody] LoggingDto loggin)
        {
            var user = await userManager.FindByEmailAsync(loggin.Username);
            if (user != null)
            {
                var CheckPasswordResult = await userManager.CheckPasswordAsync(user, loggin.Password);
                if(CheckPasswordResult)
                {
                    //Get roles for a user
                    var roles = await userManager.GetRolesAsync(user);
                    if (roles != null)
                    {
                        var jwtToken=tokenRepository.CreateToken(user, roles.ToList());
                        //Creting JWT Token
                        var response = new LogginResponseDto
                        {
                            JwtToken = jwtToken
                        };
                        return Ok(response);
                    }
                  
                }
            }
            return BadRequest("UserName  or Password is invalide");
        }
    }
}

          
using BCrypt.Net;
using ccolectivasapi.application.Features.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using LoginRequest = ccolectivasapi.application.Features.Auth.LoginRequest;

namespace ccolectivasapi.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly LoginUseCase _loginUseCase;

        public AuthController(LoginUseCase loginUseCase)
        {
            _loginUseCase = loginUseCase;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {

            var result = await _loginUseCase.ExecuteAsync(request);

            if (result == null)
                return Unauthorized();

            return Ok(result);
        }

        [Authorize(Policy = "OnlySuperAdmin")]
        [HttpGet("secure-test")]
        public IActionResult SecureTest()
        {
            return Ok("Si ves esto, el JWT funciona 🔐");
        }
    }
}

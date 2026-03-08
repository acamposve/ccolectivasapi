using ccolectivasapi.application.Features.Usuarios;
using ccolectivasapi.application.Interfaces;
using ccolectivasapi.domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ccolectivasapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UsuariosController(IUserRepository repository)
        {
            _repository = repository;
        }

        [Authorize(Policy = "OnlySuperAdmin")]
        [HttpPost("admin-empresa")]
        public async Task<IActionResult> CreateAdminEmpresa(CreateAdminEmpresaRequest request)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var usuario =  domain.User.CreateAdminEmpresa(request.Username, request.Email, passwordHash, request.EmpresaId);

            var id = await _repository.CreateAsync(usuario);

            return Ok(new { UserId = id });
        }
    }
}

using ccolectivasapi.application.Interfaces;
using ccolectivasapi.domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ccolectivasapi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmpresasController : ControllerBase
{
    private readonly IEmpresaRepository _repository;

    public EmpresasController(IEmpresaRepository repository)
    {
        _repository = repository;
    }

    // 🔐 Solo SuperAdmin puede crear empresa
    [Authorize(Policy = "OnlySuperAdmin")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Empresa empresa)
    {
        var empresaId = await _repository.CreateAsync(empresa);

        return Ok(new
        {
            EmpresaId = empresaId
        });
    }

    // 🔐 Cualquier usuario autenticado puede listar
    [Authorize]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var empresas = await _repository.GetAllAsync();
        return Ok(empresas);
    }

    [Authorize]
    [HttpGet("{empresaId:guid}")]
    public async Task<IActionResult> GetById(Guid empresaId)
    {
        var empresa = await _repository.GetByEmpresaIdAsync(empresaId);

        if (empresa == null)
            return NotFound();

        return Ok(empresa);
    }


    [Authorize]
    [HttpGet("mia")]
    public async Task<IActionResult> GetMiEmpresa()
    {
        var empresaIdClaim = User.FindFirst("empresaId")?.Value;

        if (string.IsNullOrEmpty(empresaIdClaim))
            return Forbid();

        var empresaId = Guid.Parse(empresaIdClaim);

        var empresa = await _repository.GetByEmpresaIdAsync(empresaId);

        if (empresa == null)
            return NotFound();

        return Ok(empresa);
    }


}

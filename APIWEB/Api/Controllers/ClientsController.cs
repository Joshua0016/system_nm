using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.Api.Controllers;

[ApiController]
[Route("api/clients")]
[Produces("application/json")]
[Authorize]
public class ClientsController : ControllerBase
{
    private const string CanManageClients = nameof(UserRole.Admin) + "," + nameof(UserRole.Supervisor);

    private readonly IClientService _clientService;

    public ClientsController(IClientService clientService)
    {
        _clientService = clientService;
    }

    // Filtra por código, nombre o RNC/cédula; isActive=true para solo activos
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClientResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] bool? isActive)
    {
        return Ok(await _clientService.GetAllAsync(search, isActive));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClientResponse>> GetById(int id)
    {
        return Ok(await _clientService.GetByIdAsync(id));
    }

    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<ClientResponse>> GetByCode(string code)
    {
        return Ok(await _clientService.GetByCodeAsync(code));
    }

    // Cualquier rol crea clientes (el cajero los registra al vender)
    [HttpPost]
    public async Task<ActionResult<ClientResponse>> Create([FromBody] CreateClientRequest request)
    {
        if (request.CreditLimit != 0 && !CanManage())
        {
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "Acceso denegado",
                detail: "Solo un Admin o Supervisor puede asignar límite de crédito.");
        }

        var client = await _clientService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = client.Id }, client);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = CanManageClients)]
    public async Task<ActionResult<ClientResponse>> Update(int id, [FromBody] UpdateClientRequest request)
    {
        return Ok(await _clientService.UpdateAsync(id, request));
    }

    [HttpPut("{id:int}/activate")]
    [Authorize(Roles = CanManageClients)]
    public async Task<IActionResult> Activate(int id)
    {
        await _clientService.ActivateAsync(id);

        return NoContent();
    }

    [HttpPut("{id:int}/deactivate")]
    [Authorize(Roles = CanManageClients)]
    public async Task<IActionResult> Deactivate(int id)
    {
        await _clientService.DeactivateAsync(id);

        return NoContent();
    }

    private bool CanManage()
    {
        return User.IsInRole(nameof(UserRole.Admin)) || User.IsInRole(nameof(UserRole.Supervisor));
    }
}

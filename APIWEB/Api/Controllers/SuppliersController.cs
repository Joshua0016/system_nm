using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.Api.Controllers;

[ApiController]
[Route("api/suppliers")]
[Produces("application/json")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private const string CanManageSuppliers = nameof(UserRole.Admin) + "," + nameof(UserRole.Supervisor);

    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    // Filtra por código, nombre o RNC
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SupplierResponse>>> GetAll([FromQuery] string? search)
    {
        return Ok(await _supplierService.GetAllAsync(search));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SupplierResponse>> GetById(int id)
    {
        return Ok(await _supplierService.GetByIdAsync(id));
    }

    [HttpGet("by-code/{code}")]
    public async Task<ActionResult<SupplierResponse>> GetByCode(string code)
    {
        return Ok(await _supplierService.GetByCodeAsync(code));
    }

    [HttpPost]
    [Authorize(Roles = CanManageSuppliers)]
    public async Task<ActionResult<SupplierResponse>> Create([FromBody] CreateSupplierRequest request)
    {
        var supplier = await _supplierService.CreateAsync(request);

        return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, supplier);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = CanManageSuppliers)]
    public async Task<ActionResult<SupplierResponse>> Update(int id, [FromBody] UpdateSupplierRequest request)
    {
        return Ok(await _supplierService.UpdateAsync(id, request));
    }
}

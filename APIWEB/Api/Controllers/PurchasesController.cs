using System.IdentityModel.Tokens.Jwt;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SistemaFacturacion.App.DTOs;
using SistemaFacturacion.App.Interfaces;
using SistemaFacturacion.Domain.Enums;

namespace SistemaFacturacion.Api.Controllers;

[ApiController]
[Route("api/purchases")]
[Produces("application/json")]
[Authorize]
public class PurchasesController : ControllerBase
{
    private const string CanManagePurchases = nameof(UserRole.Admin) + "," + nameof(UserRole.Supervisor);

    private readonly IPurchaseService _purchaseService;

    public PurchasesController(IPurchaseService purchaseService)
    {
        _purchaseService = purchaseService;
    }

    // search: número de factura o proveedor. productId: historial de compras de un producto
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PurchaseResponse>>> GetAll(
        [FromQuery] string? search,
        [FromQuery] int? supplierId,
        [FromQuery] int? productId)
    {
        return Ok(await _purchaseService.GetAllAsync(search, supplierId, productId));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PurchaseResponse>> GetById(int id)
    {
        return Ok(await _purchaseService.GetByIdAsync(id));
    }

    // Suma el stock y recalcula el costo promedio de cada producto
    [HttpPost]
    [Authorize(Roles = CanManagePurchases)]
    public async Task<ActionResult<CreatePurchaseResponse>> Create([FromBody] CreatePurchaseRequest request)
    {
        var userId = int.Parse(User.FindFirst(JwtRegisteredClaimNames.Sub)!.Value);

        var response = await _purchaseService.CreateAsync(request, userId);

        return CreatedAtAction(nameof(GetById), new { id = response.Purchase.Id }, response);
    }
}

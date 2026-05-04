using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropFlow.Application.DTOs;
using PropFlow.Application.Services;

namespace PropFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/properties")]
public sealed class PropertiesController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public PropertiesController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard(CancellationToken cancellationToken)
    {
        return Ok(await _propertyService.GetDashboardAsync(cancellationToken));
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PropertyDto>>> GetProperties(CancellationToken cancellationToken)
    {
        return Ok(await _propertyService.GetPropertiesAsync(cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<PropertyDto>> CreateProperty(CreatePropertyRequest request, CancellationToken cancellationToken)
    {
        var property = await _propertyService.CreatePropertyAsync(request, cancellationToken);
        return Ok(property);
    }

    [HttpPost("{propertyId:guid}/maintenance")]
    public async Task<ActionResult<MaintenanceRequestDto>> RaiseMaintenanceRequest(
        Guid propertyId,
        RaiseMaintenanceRequestRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var maintenance = await _propertyService.RaiseMaintenanceRequestAsync(propertyId, request, cancellationToken);
            return Ok(maintenance);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

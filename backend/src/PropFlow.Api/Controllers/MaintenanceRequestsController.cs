using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PropFlow.Application.DTOs;
using PropFlow.Application.Services;

namespace PropFlow.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/maintenance-requests")]
public sealed class MaintenanceRequestsController : ControllerBase
{
    private readonly IPropertyService _propertyService;

    public MaintenanceRequestsController(IPropertyService propertyService)
    {
        _propertyService = propertyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MaintenanceRequestDto>>> GetMaintenanceRequests(CancellationToken cancellationToken)
    {
        return Ok(await _propertyService.GetMaintenanceRequestsAsync(cancellationToken));
    }

    [HttpPost("{requestId:guid}/assign")]
    public async Task<ActionResult<MaintenanceRequestDto>> Assign(
        Guid requestId,
        AssignMaintenanceRequestRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _propertyService.AssignMaintenanceRequestAsync(requestId, request, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("{requestId:guid}/resolve")]
    public async Task<ActionResult<MaintenanceRequestDto>> Resolve(Guid requestId, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _propertyService.ResolveMaintenanceRequestAsync(requestId, cancellationToken));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}

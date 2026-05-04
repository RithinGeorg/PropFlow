using PropFlow.Application.DTOs;

namespace PropFlow.Application.Services;

public interface IPropertyService
{
    Task<DashboardDto> GetDashboardAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<PropertyDto>> GetPropertiesAsync(CancellationToken cancellationToken);
    Task<PropertyDto> CreatePropertyAsync(CreatePropertyRequest request, CancellationToken cancellationToken);
    Task<MaintenanceRequestDto> RaiseMaintenanceRequestAsync(Guid propertyId, RaiseMaintenanceRequestRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<MaintenanceRequestDto>> GetMaintenanceRequestsAsync(CancellationToken cancellationToken);
    Task<MaintenanceRequestDto> AssignMaintenanceRequestAsync(Guid requestId, AssignMaintenanceRequestRequest request, CancellationToken cancellationToken);
    Task<MaintenanceRequestDto> ResolveMaintenanceRequestAsync(Guid requestId, CancellationToken cancellationToken);
}

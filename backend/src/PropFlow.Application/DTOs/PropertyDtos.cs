using System.ComponentModel.DataAnnotations;

namespace PropFlow.Application.DTOs;

public sealed record DashboardDto(
    int TotalProperties,
    int OccupiedProperties,
    int OpenMaintenanceRequests,
    decimal AverageWeeklyRent);

public sealed record PropertyDto(
    Guid Id,
    string Address,
    string Suburb,
    string State,
    string PostCode,
    decimal WeeklyRent,
    string Status,
    int ActiveLeaseCount,
    int OpenMaintenanceCount);

public sealed record MaintenanceRequestDto(
    Guid Id,
    Guid PropertyId,
    string PropertyAddress,
    string Summary,
    string Description,
    string Priority,
    string Status,
    string? AssignedTo,
    DateTime CreatedOnUtc,
    DateTime? ResolvedOnUtc);

public sealed class CreatePropertyRequest
{
    [Required]
    [MaxLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Suburb { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string State { get; set; } = string.Empty;

    [Required]
    [MaxLength(12)]
    public string PostCode { get; set; } = string.Empty;

    [Range(1, 100000)]
    public decimal WeeklyRent { get; set; }
}

public sealed class RaiseMaintenanceRequestRequest
{
    [Required]
    [MaxLength(150)]
    public string Summary { get; set; } = string.Empty;

    [Required]
    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Priority { get; set; } = string.Empty;
}

public sealed class AssignMaintenanceRequestRequest
{
    [Required]
    [MaxLength(100)]
    public string Tradesperson { get; set; } = string.Empty;
}
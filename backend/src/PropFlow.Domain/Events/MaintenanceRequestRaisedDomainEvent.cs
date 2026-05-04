using PropFlow.Domain.Common;

namespace PropFlow.Domain.Events;

public sealed record MaintenanceRequestRaisedDomainEvent(
    Guid PropertyId,
    Guid MaintenanceRequestId,
    string Summary,
    DateTime OccurredOnUtc) : IDomainEvent;

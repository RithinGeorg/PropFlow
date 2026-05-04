using PropFlow.Domain.Common;

namespace PropFlow.Domain.Events;

public sealed record PropertyCreatedDomainEvent(
    Guid PropertyId,
    string Address,
    DateTime OccurredOnUtc) : IDomainEvent;

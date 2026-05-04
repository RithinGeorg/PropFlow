namespace PropFlow.Domain.Common;

/// <summary>
/// Marker interface for events raised inside the domain model.
/// The Infrastructure layer writes these to the outbox table.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredOnUtc { get; }
}

using Store001Api.Domain.Primitives;

namespace Store001Api.Application.Abstractions;

/// <summary>
/// Dispatches domain events to their registered handlers after persistence.
/// </summary>
public interface IDomainEventDispatcher
{
    Task DispatchAsync(IDomainEvent domainEvent, CancellationToken cancellationToken = default);
}

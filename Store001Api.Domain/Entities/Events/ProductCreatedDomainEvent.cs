using Store001Api.Domain.Primitives;

namespace Store001Api.Domain.Entities.Events;

/// <summary>
/// Raised when a new product is successfully created and persisted.
/// Handlers can react to send notifications, update read models, or trigger workflows.
/// </summary>
public sealed record ProductCreatedDomainEvent(Guid ProductId) : IDomainEvent;

using MediatR;

namespace CoolCycle_Backend.Domain.Shared;

public interface IDomainEvent : INotification
{
    Guid Id { get; }

    DateTime OccurredOn { get; }
}

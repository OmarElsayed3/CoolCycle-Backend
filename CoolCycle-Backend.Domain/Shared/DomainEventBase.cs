namespace CoolCycle_Backend.Domain.Shared;

public record DomainEventBase : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();

    public DateTime OccurredOn { get; } = SystemClock.Now;
}

using CoolCycle_Backend.Domain.Shared;

namespace CoolCycle_Backend.Domain.Identity.Event;

public record UserRegisteredDomainEvent(User User) : DomainEventBase;

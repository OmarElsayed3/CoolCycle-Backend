namespace CoolCycle_Backend.Domain.Shared;

public interface IHasKey<TType>
{
    TType Id { get; set; }
}

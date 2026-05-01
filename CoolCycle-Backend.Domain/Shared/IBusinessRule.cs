namespace CoolCycle_Backend.Domain.Shared;

public interface IBusinessRule
{
    bool IsBroken();

    string MessageKey { get; }
}

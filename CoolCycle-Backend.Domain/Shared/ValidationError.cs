namespace CoolCycle_Backend.Domain.Shared;

public sealed record ValidationError(Error[] Errors) : Error("Validation.General", ErrorType.Validation);

namespace CoolCycle_Backend.Domain.Shared;

public interface IAuditableEntity
{
    Guid CreatedBy { get; set; }
    DateTime CreatedOnUtc { get; set; }
    Guid LastModifiedBy { get; set; }
    DateTime LastModifiedOnUtc { get; set; }
}

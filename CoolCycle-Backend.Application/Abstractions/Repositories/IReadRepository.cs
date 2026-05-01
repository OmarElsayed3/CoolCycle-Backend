using Ardalis.Specification;

namespace CoolCycle_Backend.Application.Abstractions.Repositories;

public interface IReadRepository<TEntity> : IReadRepositoryBase<TEntity> where TEntity : class;

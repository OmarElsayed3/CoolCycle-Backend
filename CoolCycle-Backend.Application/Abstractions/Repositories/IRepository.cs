using Ardalis.Specification;

namespace CoolCycle_Backend.Application.Abstractions.Repositories;

public interface IRepository<TEntity> : IRepositoryBase<TEntity> where TEntity : class;

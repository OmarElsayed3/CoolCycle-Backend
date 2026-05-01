using Ardalis.Specification.EntityFrameworkCore;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Infrastructure.Database;

namespace CoolCycle_Backend.Infrastructure.Repositories;

public class ReadRepository<TEntity>(ApplicationDbContext dbContext)
    : RepositoryBase<TEntity>(dbContext), IReadRepository<TEntity> where TEntity : class;

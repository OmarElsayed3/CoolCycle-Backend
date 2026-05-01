using Ardalis.Specification.EntityFrameworkCore;
using CoolCycle_Backend.Application.Abstractions.Repositories;
using CoolCycle_Backend.Infrastructure.Database;

namespace Infrastructure.Repositories;

public class Repository<TEntity>(ApplicationDbContext dbContext)
    : RepositoryBase<TEntity>(dbContext), IRepository<TEntity> where TEntity : class;

using CoolCycle_Backend.Domain.Shared;
using MediatR;

namespace CoolCycle_Backend.Application.Abstractions.Messaging;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;

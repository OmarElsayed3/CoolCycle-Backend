using CoolCycle_Backend.Domain.Shared;
using MediatR;

namespace CoolCycle_Backend.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;

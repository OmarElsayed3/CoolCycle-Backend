using CoolCycle_Backend.Domain.Shared;
using MediatR;

namespace CoolCycle_Backend.Application.Abstractions.Messaging;

public interface ICommand : IRequest<Result>, IBaseCommand;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;

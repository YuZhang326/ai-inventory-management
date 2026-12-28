using MediatR;

namespace AIInventory.Application.Common.Messaging;

public interface ICommand : IRequest
{
}

public interface ICommand<TResponse>
    : IRequest<TResponse>
{
}
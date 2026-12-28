using MediatR;

namespace AIInventory.Application.Common.Messaging;

public interface IQuery<TResponse>
    : IRequest<TResponse>
{
}
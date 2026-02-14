using MYK.Cqrs;
using MYK.Model.Messages;
using MediatR;

namespace Productsvc.Models.Commands
{
    public record TestMessage(ProductCreatedEvent ProductCreatedEvent) : IRequest<CqrsResponse>;
}

using MediatR;

namespace Productsvc.Models.Commands
{
    using Models.Request;
    using MYK.Cqrs;

    public record CreateBlobCommand(CreateBlobRequest Request) : IRequest<CqrsResponse>;
    public record UploadCommand(UploadBlobRequest Request) : IRequest<CqrsResponse>;
    public record CreateContentCommand(CreateContentRequest Request) :IRequest<CqrsResponse>;
    public record DeleteBlobCommand(DeleteBlobRequest Request) : IRequest<CqrsResponse>;
}

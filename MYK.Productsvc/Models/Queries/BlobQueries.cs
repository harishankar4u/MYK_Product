using MediatR;

namespace Productsvc.Models.Queries
{
    using Productsvc.Models.Request;
    using MYK.Cqrs;

    public record GetBlobQuery(GetBlobRequest Request) : IRequest<CqrsResponse>;
    public record GetUrlQuery(string directory, string fileNameWithextension, int minutes) : IRequest<CqrsResponse>;
}

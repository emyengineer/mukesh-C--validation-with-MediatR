using MediatR;
using cqrs_and_mediatr.Features.Products.Dtos;

namespace cqrs_and_mediatr.Features.Products.Queries.Get
{
    public record GetProductQuery(Guid Id) : IRequest<ProductDto?>
    {
    }
}

using cqrs_and_mediatr.Features.Products.Dtos;
using MediatR;

namespace cqrs_and_mediatr.Features.Products.Queries.List
{
    public record ListProductsQuery : IRequest<List<ProductDto>>
    {

    }
}

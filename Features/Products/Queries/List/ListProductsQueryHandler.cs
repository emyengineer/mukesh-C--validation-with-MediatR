using cqrs_and_mediatr.Features.Products.Dtos;
using cqrs_and_mediatr.Persistent;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace cqrs_and_mediatr.Features.Products.Queries.List
{
    public class ListProductsQueryHandler(AppDbContext dbContext) : IRequestHandler<ListProductsQuery, List<ProductDto>>
    {
        public async Task<List<ProductDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await dbContext.Products
                .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price)).ToListAsync();
            return products;
        }
    }
    
}

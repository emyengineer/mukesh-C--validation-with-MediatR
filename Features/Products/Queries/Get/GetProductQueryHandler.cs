using cqrs_and_mediatr.Persistent;

namespace cqrs_and_mediatr.Features.Products.Queries.Get
{
    public class GetProductQueryHandler(AppDbContext dbContext) : MediatR.IRequestHandler<GetProductQuery, Dtos.ProductDto?>
    {
        public async Task<Dtos.ProductDto?> Handle(GetProductQuery request, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.FindAsync(new object?[] { request.Id }, cancellationToken);
            if (product == null)
            {
                return null;
            }
            return new Dtos.ProductDto(product.Id, product.Name, product.Description, product.Price);
        }
    }
   
}

using cqrs_and_mediatr.Persistent;

namespace cqrs_and_mediatr.Features.Products.Commands.Create
{
    public class CreateProductCommandHandler(AppDbContext dbContext) : MediatR.IRequestHandler<CreateProductCommand, Guid>
    {
        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var product = new Domain.Product(request.Name, request.Description, request.Price);
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync(cancellationToken);
            return product.Id;
        }
    }
    
}

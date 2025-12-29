using cqrs_and_mediatr.Persistent;

namespace cqrs_and_mediatr.Features.Products.Commands.Update
{
    public class UpdateProductCommandHandler(AppDbContext dbContext) : MediatR.IRequestHandler<UpdateProductCommand>
    {
        public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.FindAsync(new object?[] { request.ID }, cancellationToken);
            if (product == null)
            {
                return;
            }
            product.Update(request.Name, request.Description, request.Price);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
    
}

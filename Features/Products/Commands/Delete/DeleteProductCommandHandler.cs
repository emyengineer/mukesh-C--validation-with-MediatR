using cqrs_and_mediatr.Persistent;

namespace cqrs_and_mediatr.Features.Products.Commands.Delete
{
    public class DeleteProductCommandHandler(AppDbContext dbContext) : MediatR.IRequestHandler<DeleteProductCommand>
    {
        public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await dbContext.Products.FindAsync(new object?[] { request.id }, cancellationToken);
            if (product == null)
            {
                return;
            }
            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}

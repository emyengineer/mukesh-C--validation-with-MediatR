namespace cqrs_and_mediatr.Features.Products.Commands.Update
{
    public record UpdateProductCommand(Guid ID, string Name, string Description, decimal Price ) : MediatR.IRequest;
    
}

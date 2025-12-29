namespace cqrs_and_mediatr.Features.Products.Commands.Create
{
    public record CreateProductCommand(string Name, string Description, decimal Price) : MediatR.IRequest<Guid>
    {



    }
}

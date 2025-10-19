namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Databases;
using ApiProduct.Services;
using ApiProduct.Exceptions;
using MediatR;

public static class DeleteProduct
{
    public sealed record Command(Guid ProductId) : IRequest;

    public sealed class Handler(ProductDbContext dbContext)
        : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var recordToDelete = await dbContext.Products
                .GetById(request.ProductId, cancellationToken: cancellationToken);
            dbContext.Remove(recordToDelete);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Databases;
using ApiProduct.Services;
using ApiProduct.Domain.Products.Models;
using ApiProduct.Exceptions;
using Mappings;
using MediatR;

public static class UpdateProduct
{
    public sealed record Command(Guid ProductId, ProductForUpdateDto UpdatedProductData) : IRequest;

    public sealed class Handler(ProductDbContext dbContext)
        : IRequestHandler<Command>
    {
        public async Task Handle(Command request, CancellationToken cancellationToken)
        {
            var productToUpdate = await dbContext.Products.GetById(request.ProductId, cancellationToken: cancellationToken);
            var productToAdd = request.UpdatedProductData.ToProductForUpdate();
            productToUpdate.Update(productToAdd);

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Databases;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Domain.Products.Models;
using ApiProduct.Services;
using ApiProduct.Exceptions;
using Mappings;
using MediatR;

public static class AddProduct
{
    public sealed record Command(ProductForCreationDto ProductToAdd) : IRequest<ProductDto>;

    public sealed class Handler(ProductDbContext dbContext)
        : IRequestHandler<Command, ProductDto>
    {
        public async Task<ProductDto> Handle(Command request, CancellationToken cancellationToken)
        {
            var productToAdd = request.ProductToAdd.ToProductForCreation();
            var product = Product.Create(productToAdd);

            await dbContext.Products.AddAsync(product, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);

            return product.ToProductDto();
        }
    }
}
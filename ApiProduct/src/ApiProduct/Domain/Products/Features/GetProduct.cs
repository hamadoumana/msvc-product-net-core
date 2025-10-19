namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Databases;
using ApiProduct.Exceptions;
using Mappings;
using MediatR;
using Microsoft.EntityFrameworkCore;

public static class GetProduct
{
    public sealed record Query(Guid ProductId) : IRequest<ProductDto>;

    public sealed class Handler(ProductDbContext dbContext)
        : IRequestHandler<Query, ProductDto>
    {
        public async Task<ProductDto> Handle(Query request, CancellationToken cancellationToken)
        {
            var result = await dbContext.Products
                .AsNoTracking()
                .GetById(request.ProductId, cancellationToken);
            return result.ToProductDto();
        }
    }
}
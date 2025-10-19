namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Databases;
using ApiProduct.Exceptions;
using ApiProduct.Resources;
using Mappings;
using Microsoft.EntityFrameworkCore;
using MediatR;
using QueryKit;
using QueryKit.Configuration;

public static class GetProductList
{
    public sealed record Query(ProductParametersDto QueryParameters) : IRequest<PagedList<ProductDto>>;

    public sealed class Handler(ProductDbContext dbContext)
        : IRequestHandler<Query, PagedList<ProductDto>>
    {
        public async Task<PagedList<ProductDto>> Handle(Query request, CancellationToken cancellationToken)
        {
            var collection = dbContext.Products.AsNoTracking();

            var queryKitConfig = new CustomQueryKitConfiguration();
            var queryKitData = new QueryKitData()
            {
                Filters = request.QueryParameters.Filters,
                SortOrder = request.QueryParameters.SortOrder,
                Configuration = queryKitConfig
            };
            var appliedCollection = collection.ApplyQueryKit(queryKitData);
            var dtoCollection = appliedCollection.ToProductDtoQueryable();

            return await PagedList<ProductDto>.CreateAsync(dtoCollection,
                request.QueryParameters.PageNumber,
                request.QueryParameters.PageSize,
                cancellationToken);
        }
    }
}
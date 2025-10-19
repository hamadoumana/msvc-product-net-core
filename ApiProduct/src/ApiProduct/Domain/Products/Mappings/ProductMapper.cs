namespace ApiProduct.Domain.Products.Mappings;

using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Domain.Products.Models;
using Riok.Mapperly.Abstractions;

[Mapper]
public static partial class ProductMapper
{
    public static partial ProductForCreation ToProductForCreation(this ProductForCreationDto productForCreationDto);
    public static partial ProductForUpdate ToProductForUpdate(this ProductForUpdateDto productForUpdateDto);
    public static partial ProductDto ToProductDto(this Product product);
    public static partial IQueryable<ProductDto> ToProductDtoQueryable(this IQueryable<Product> product);
}
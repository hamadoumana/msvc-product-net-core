namespace ApiProduct.Domain.Products.Dtos;

using ApiProduct.Resources;

public sealed class ProductParametersDto : BasePaginationParameters
{
    public string? Filters { get; set; }
    public string? SortOrder { get; set; }
}

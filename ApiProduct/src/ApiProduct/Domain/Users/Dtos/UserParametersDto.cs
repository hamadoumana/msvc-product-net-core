namespace ApiProduct.Domain.Users.Dtos;

using ApiProduct.Resources;

public sealed class UserParametersDto : BasePaginationParameters
{
    public string? Filters { get; set; }
    public string? SortOrder { get; set; }
}

namespace ApiProduct.SharedTestHelpers.Fakes.Product;

using AutoBogus;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Dtos;

public sealed class FakeProductForCreationDto : AutoFaker<ProductForCreationDto>
{
    public FakeProductForCreationDto()
    {
    }
}
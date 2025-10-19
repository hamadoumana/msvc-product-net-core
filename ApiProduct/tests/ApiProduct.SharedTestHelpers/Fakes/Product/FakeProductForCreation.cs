namespace ApiProduct.SharedTestHelpers.Fakes.Product;

using AutoBogus;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Models;

public sealed class FakeProductForCreation : AutoFaker<ProductForCreation>
{
    public FakeProductForCreation()
    {
    }
}
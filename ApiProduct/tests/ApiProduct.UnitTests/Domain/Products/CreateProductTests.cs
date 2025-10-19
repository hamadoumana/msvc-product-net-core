namespace ApiProduct.UnitTests.Domain.Products;

using ApiProduct.SharedTestHelpers.Fakes.Product;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.DomainEvents;
using Bogus;
using FluentAssertions.Extensions;
using ValidationException = ApiProduct.Exceptions.ValidationException;

public class CreateProductTests
{
    private readonly Faker _faker;

    public CreateProductTests()
    {
        _faker = new Faker();
    }
    
    [Fact]
    public void can_create_valid_product()
    {
        // Arrange
        var productToCreate = new FakeProductForCreation().Generate();
        
        // Act
        var product = Product.Create(productToCreate);

        // Assert
        product.Name.Should().Be(productToCreate.Name);
        product.Price.Should().Be(productToCreate.Price);
        product.Description.Should().Be(productToCreate.Description);
        product.Quantity.Should().Be(productToCreate.Quantity);
    }

    [Fact]
    public void queue_domain_event_on_create()
    {
        // Arrange
        var productToCreate = new FakeProductForCreation().Generate();
        
        // Act
        var product = Product.Create(productToCreate);

        // Assert
        product.DomainEvents.Count.Should().Be(1);
        product.DomainEvents.FirstOrDefault().Should().BeOfType(typeof(ProductCreated));
    }
}
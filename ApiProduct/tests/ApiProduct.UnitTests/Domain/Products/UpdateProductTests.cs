namespace ApiProduct.UnitTests.Domain.Products;

using ApiProduct.SharedTestHelpers.Fakes.Product;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.DomainEvents;
using Bogus;
using FluentAssertions.Extensions;
using ValidationException = ApiProduct.Exceptions.ValidationException;

public class UpdateProductTests
{
    private readonly Faker _faker;

    public UpdateProductTests()
    {
        _faker = new Faker();
    }
    
    [Fact]
    public void can_update_product()
    {
        // Arrange
        var product = new FakeProductBuilder().Build();
        var updatedProduct = new FakeProductForUpdate().Generate();
        
        // Act
        product.Update(updatedProduct);

        // Assert
        product.Name.Should().Be(updatedProduct.Name);
        product.Price.Should().Be(updatedProduct.Price);
        product.Description.Should().Be(updatedProduct.Description);
        product.Quantity.Should().Be(updatedProduct.Quantity);
    }
    
    [Fact]
    public void queue_domain_event_on_update()
    {
        // Arrange
        var product = new FakeProductBuilder().Build();
        var updatedProduct = new FakeProductForUpdate().Generate();
        product.DomainEvents.Clear();
        
        // Act
        product.Update(updatedProduct);

        // Assert
        product.DomainEvents.Count.Should().Be(1);
        product.DomainEvents.FirstOrDefault().Should().BeOfType(typeof(ProductUpdated));
    }
}
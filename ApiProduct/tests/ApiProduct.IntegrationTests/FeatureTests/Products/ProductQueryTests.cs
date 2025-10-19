namespace ApiProduct.IntegrationTests.FeatureTests.Products;

using ApiProduct.SharedTestHelpers.Fakes.Product;
using ApiProduct.Domain.Products.Features;
using Domain;
using FluentAssertions.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class ProductQueryTests : TestBase
{
    [Fact]
    public async Task can_get_existing_product_with_accurate_props()
    {
        // Arrange
        var testingServiceScope = new TestingServiceScope();
        var productOne = new FakeProductBuilder().Build();
        await testingServiceScope.InsertAsync(productOne);

        // Act
        var query = new GetProduct.Query(productOne.Id);
        var product = await testingServiceScope.SendAsync(query);

        // Assert
        product.Name.Should().Be(productOne.Name);
        product.Price.Should().Be(productOne.Price);
        product.Description.Should().Be(productOne.Description);
        product.Quantity.Should().Be(productOne.Quantity);
    }

    [Fact]
    public async Task get_product_throws_notfound_exception_when_record_does_not_exist()
    {
        // Arrange
        var testingServiceScope = new TestingServiceScope();
        var badId = Guid.NewGuid();

        // Act
        var query = new GetProduct.Query(badId);
        Func<Task> act = () => testingServiceScope.SendAsync(query);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();
    }
}
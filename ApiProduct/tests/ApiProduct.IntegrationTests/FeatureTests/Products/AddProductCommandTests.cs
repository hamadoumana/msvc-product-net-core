namespace ApiProduct.IntegrationTests.FeatureTests.Products;

using ApiProduct.SharedTestHelpers.Fakes.Product;
using Domain;
using FluentAssertions.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using ApiProduct.Domain.Products.Features;

public class AddProductCommandTests : TestBase
{
    [Fact]
    public async Task can_add_new_product_to_db()
    {
        // Arrange
        var testingServiceScope = new TestingServiceScope();
        var productOne = new FakeProductForCreationDto().Generate();

        // Act
        var command = new AddProduct.Command(productOne);
        var productReturned = await testingServiceScope.SendAsync(command);
        var productCreated = await testingServiceScope.ExecuteDbContextAsync(db => db.Products
            .FirstOrDefaultAsync(p => p.Id == productReturned.Id));

        // Assert
        productReturned.Name.Should().Be(productOne.Name);
        productReturned.Price.Should().Be(productOne.Price);
        productReturned.Description.Should().Be(productOne.Description);
        productReturned.Quantity.Should().Be(productOne.Quantity);

        productCreated.Name.Should().Be(productOne.Name);
        productCreated.Price.Should().Be(productOne.Price);
        productCreated.Description.Should().Be(productOne.Description);
        productCreated.Quantity.Should().Be(productOne.Quantity);
    }
}
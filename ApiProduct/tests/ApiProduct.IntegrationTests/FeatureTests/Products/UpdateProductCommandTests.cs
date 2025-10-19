namespace ApiProduct.IntegrationTests.FeatureTests.Products;

using ApiProduct.SharedTestHelpers.Fakes.Product;
using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Domain.Products.Features;
using Domain;
using FluentAssertions.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

public class UpdateProductCommandTests : TestBase
{
    [Fact]
    public async Task can_update_existing_product_in_db()
    {
        // Arrange
        var testingServiceScope = new TestingServiceScope();
        var product = new FakeProductBuilder().Build();
        await testingServiceScope.InsertAsync(product);
        var updatedProductDto = new FakeProductForUpdateDto().Generate();

        // Act
        var command = new UpdateProduct.Command(product.Id, updatedProductDto);
        await testingServiceScope.SendAsync(command);
        var updatedProduct = await testingServiceScope
            .ExecuteDbContextAsync(db => db.Products
                .FirstOrDefaultAsync(p => p.Id == product.Id));

        // Assert
        updatedProduct.Name.Should().Be(updatedProductDto.Name);
        updatedProduct.Price.Should().Be(updatedProductDto.Price);
        updatedProduct.Description.Should().Be(updatedProductDto.Description);
        updatedProduct.Quantity.Should().Be(updatedProductDto.Quantity);
    }
}
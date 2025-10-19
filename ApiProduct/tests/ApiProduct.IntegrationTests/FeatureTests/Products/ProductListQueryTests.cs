namespace ApiProduct.IntegrationTests.FeatureTests.Products;

using ApiProduct.Domain.Products.Dtos;
using ApiProduct.SharedTestHelpers.Fakes.Product;
using ApiProduct.Domain.Products.Features;
using Domain;
using System.Threading.Tasks;

public class ProductListQueryTests : TestBase
{
    
    [Fact]
    public async Task can_get_product_list()
    {
        // Arrange
        var testingServiceScope = new TestingServiceScope();
        var productOne = new FakeProductBuilder().Build();
        var productTwo = new FakeProductBuilder().Build();
        var queryParameters = new ProductParametersDto();

        await testingServiceScope.InsertAsync(productOne, productTwo);

        // Act
        var query = new GetProductList.Query(queryParameters);
        var products = await testingServiceScope.SendAsync(query);

        // Assert
        products.Count.Should().BeGreaterThanOrEqualTo(2);
    }
}
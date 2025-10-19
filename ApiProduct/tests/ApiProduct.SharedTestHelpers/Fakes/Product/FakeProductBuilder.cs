namespace ApiProduct.SharedTestHelpers.Fakes.Product;

using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Models;

public class FakeProductBuilder
{
    private ProductForCreation _creationData = new FakeProductForCreation().Generate();

    public FakeProductBuilder WithModel(ProductForCreation model)
    {
        _creationData = model;
        return this;
    }
    
    public FakeProductBuilder WithName(string name)
    {
        _creationData.Name = name;
        return this;
    }
    
    public FakeProductBuilder WithPrice(double price)
    {
        _creationData.Price = price;
        return this;
    }
    
    public FakeProductBuilder WithDescription(string description)
    {
        _creationData.Description = description;
        return this;
    }
    
    public FakeProductBuilder WithQuantity(int quantity)
    {
        _creationData.Quantity = quantity;
        return this;
    }
    
    public Product Build()
    {
        var result = Product.Create(_creationData);
        return result;
    }
}
namespace ApiProduct.Domain.Products;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Destructurama.Attributed;
using ApiProduct.Exceptions;
using ApiProduct.Domain.Products.Models;
using ApiProduct.Domain.Products.DomainEvents;


public class Product : BaseEntity
{
    [Column("Name")]
    public string Name { get; private set; }

    public double Price { get; private set; }

    public string Description { get; private set; }

    public int Quantity { get; private set; }

    // Add Props Marker -- Deleting this comment will cause the add props utility to be incomplete


    public static Product Create(ProductForCreation productForCreation)
    {
        var newProduct = new Product();

        newProduct.Name = productForCreation.Name;
        newProduct.Price = productForCreation.Price;
        newProduct.Description = productForCreation.Description;
        newProduct.Quantity = productForCreation.Quantity;

        newProduct.QueueDomainEvent(new ProductCreated(){ Product = newProduct });
        
        return newProduct;
    }

    public Product Update(ProductForUpdate productForUpdate)
    {
        Name = productForUpdate.Name;
        Price = productForUpdate.Price;
        Description = productForUpdate.Description;
        Quantity = productForUpdate.Quantity;

        QueueDomainEvent(new ProductUpdated(){ Id = Id });
        return this;
    }

    // Add Prop Methods Marker -- Deleting this comment will cause the add props utility to be incomplete
    
    protected Product() { } // For EF + Mocking
}
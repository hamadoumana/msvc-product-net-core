namespace ApiProduct.Domain.Products.Models;

using Destructurama.Attributed;

public sealed record ProductForUpdate
{
    public string Name { get; set; }
    public double Price { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
}

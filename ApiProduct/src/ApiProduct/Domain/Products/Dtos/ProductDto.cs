namespace ApiProduct.Domain.Products.Dtos;

using Destructurama.Attributed;

public sealed record ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double Price { get; set; }
    public string Description { get; set; }
    public int Quantity { get; set; }
}

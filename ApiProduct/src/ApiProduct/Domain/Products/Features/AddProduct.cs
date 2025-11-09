
namespace ApiProduct.Domain.Products.Features;

using ApiProduct.Databases;
using ApiProduct.Domain.Products;
using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Domain.Products.Models;
using ApiProduct.Exceptions;
using ApiProduct.Services;
using ApiProduct.Domain.Products.Mappings;
using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using SharedKernel.Messages;

public static class AddProduct
{
	public sealed record Command(ProductForCreationDto ProductToAdd) : IRequest<ProductDto>;

	public sealed class Handler : IRequestHandler<Command, ProductDto>
	{
		private readonly ProductDbContext _dbContext;
		private readonly IPublishEndpoint _publishEndpoint;
		private readonly ILogger<Handler> _logger;

		public Handler(ProductDbContext dbContext, IPublishEndpoint publishEndpoint, ILogger<Handler> logger)
		{
			_dbContext = dbContext;
			_publishEndpoint = publishEndpoint;
			_logger = logger;
		}

		public async Task<ProductDto> Handle(Command request, CancellationToken cancellationToken)
		{
			var productToAdd = request.ProductToAdd.ToProductForCreation();
			var product = Product.Create(productToAdd);

			await _dbContext.Products.AddAsync(product, cancellationToken);
			await _dbContext.SaveChangesAsync(cancellationToken);

			try
			{
				await _publishEndpoint.Publish<ICreatedProductMessage>(
					new CreatedProductMessage { ProductId = product.Id,Price=product.Price,Description=product.Description,Quantity=product.Quantity}
				);

				_logger.LogInformation("Created product message sent for product ID {ProductId}", product.Id);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Failed to send created product message for product ID {ProductId}", product.Id);
				throw;
			}

			return product.ToProductDto();
		}
	}
}

namespace ApiProduct.Domain.DomainDirectory.Features;

using SharedKernel.Messages;
using MassTransit;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Threading;
using System.Threading.Tasks;

public static class ProductCreatedProducer
{
    public sealed record ProductCreatedProducerCommand : IRequest;

    public sealed class Handler(IPublishEndpoint publishEndpoint) : IRequestHandler<ProductCreatedProducerCommand>
    {

        public async Task Handle(ProductCreatedProducerCommand request, CancellationToken cancellationToken)
        {
            var message = new CreatedProductMessage
            {
                // map content to message here
            };
            await publishEndpoint.Publish<ICreatedProductMessage>(message, cancellationToken);
        }
    }
}
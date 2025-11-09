namespace ApiProduct.Extensions.Services.ProducerRegistrations;

using MassTransit;
using MassTransit.RabbitMqTransport;
using SharedKernel.Messages;
using RabbitMQ.Client;

public static class ProductCreatedEndpointRegistrationRegistration
{
    public static void ProductCreatedEndpointRegistration(this IRabbitMqBusFactoryConfigurator cfg)
    {
        cfg.Message<ICreatedProductMessage>(e => e.SetEntityName("created-generation-product-exchange")); // name of the primary exchange
        cfg.Publish<ICreatedProductMessage>(e => e.ExchangeType = ExchangeType.Fanout); // primary exchange type
    }
}
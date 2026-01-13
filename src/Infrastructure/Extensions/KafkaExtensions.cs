using Application.Kafka.Consumers.Handlers;
using Application.Kafka.Consumers.MessageValues;
using Application.Kafka.Producers.MessageValues;
using Application.Kafka.Serialiser;
using Itmo.Dev.Platform.Common.Extensions;
using Itmo.Dev.Platform.Kafka.Configuration;
using Itmo.Dev.Platform.Kafka.Extensions;
using Itmo.Dev.Platform.MessagePersistence;
using Itmo.Dev.Platform.MessagePersistence.Postgres.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure.Extensions;

public static class KafkaExtensions
{
    public static IServiceCollection AddKafka(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // https://github.com/itmo-is-dev/platform/wiki/Kafka:-Configuration
        services.AddPlatformKafka(builder => builder
            .ConfigureOptions(configuration.GetSection("Kafka"))

            .AddAdminCreateProducer(configuration)
            .AddBanChangedProducer(configuration)
            .AddRefundStatusChangedProducer(configuration)

            .AddAccountDeletedConsumer(configuration)
            .AddAdminCreateConsumer(configuration));

        return services;
    }

    public static IServiceCollection AddMessagePersistence(this IServiceCollection services)
    {
        services.AddUtcDateTimeProvider();
        services.AddSingleton(new Newtonsoft.Json.JsonSerializerSettings());

        services.AddPlatformMessagePersistence(builder => builder
            .WithDefaultPublisherOptions("MessagePersistence:Publisher:Default")
            .UsePostgresPersistence(
                configurator => configurator.ConfigureOptions("MessagePersistence")));

        return services;
    }

    private static IKafkaConfigurationBuilder AddAdminCreateProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<long>()
            .WithValue<AdminCreatedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:AdminCreatedMessage"))
            .SerializeKeyWith<LongSerializerDeserializer>()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddBanChangedProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<long>()
            .WithValue<BanChangedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:BanChangedMessage"))
            .SerializeKeyWith<LongSerializerDeserializer>()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddRefundStatusChangedProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<long>()
            .WithValue<RefundStatusChangedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:RefundStatusChangedMessage"))
            .SerializeKeyWith<LongSerializerDeserializer>()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddAccountDeletedConsumer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddConsumer(c => c
            .WithKey<long>()
            .WithValue<AccountDeletedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Consumers:AccountDeletedMessage"))
            .DeserializeKeyWith<LongSerializerDeserializer>()
            .DeserializeValueWithNewtonsoft()
            .HandleInboxWith<AccountDeletedHandler>());
    }

    private static IKafkaConfigurationBuilder AddAdminCreateConsumer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddConsumer(c => c
            .WithKey<long>()
            .WithValue<AdminCreateMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Consumers:AdminCreateMessage"))
            .DeserializeKeyWith<LongSerializerDeserializer>()
            .DeserializeValueWithNewtonsoft()
            .HandleInboxWith<AdminCreateHandler>());
    }
}
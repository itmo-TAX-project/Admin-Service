using Application.Kafka.Consumers.MessageValues;
using Application.Ports.ProducersPorts;
using Itmo.Dev.Platform.Kafka.Configuration;
using Itmo.Dev.Platform.Kafka.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Kafka.Consumers.Handlers;
using Presentation.Kafka.Consumers.Keys;
using Presentation.Kafka.Producers;
using Presentation.Kafka.Producers.Keys;
using Presentation.Kafka.Producers.Values;

namespace Presentation.Extensions;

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
        services.AddScoped<IAdminProducer, AdminProducer>();

        return services;
    }

    private static IKafkaConfigurationBuilder AddAdminCreateProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<AdminCreatedMessageKey>()
            .WithValue<AdminCreatedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:AdminCreatedMessage"))
            .SerializeKeyWithNewtonsoft()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddBanChangedProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<BanChangedMessageKey>()
            .WithValue<BanChangedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:BanChangedMessage"))
            .SerializeKeyWithNewtonsoft()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddRefundStatusChangedProducer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddProducer(p => p
            .WithKey<MakeRefundKeyMessage>()
            .WithValue<MakeRefundMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Producers:RefundStatusChangedMessage"))
            .SerializeKeyWithNewtonsoft()
            .SerializeValueWithNewtonsoft()
            .WithOutbox());
    }

    private static IKafkaConfigurationBuilder AddAccountDeletedConsumer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddConsumer(c => c
            .WithKey<AccountDeletedMessageKey>()
            .WithValue<AccountDeletedMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Consumers:AccountDeletedMessage"))
            .DeserializeKeyWithNewtonsoft()
            .DeserializeValueWithNewtonsoft()
            .HandleInboxWith<AccountDeletedHandler>());
    }

    private static IKafkaConfigurationBuilder AddAdminCreateConsumer(
        this IKafkaConfigurationBuilder builder,
        IConfiguration configuration)
    {
        return builder.AddConsumer(c => c
            .WithKey<AdminCreateMessageKey>()
            .WithValue<AdminCreateMessage>()
            .WithConfiguration(configuration.GetSection("Kafka:Consumers:AdminCreateMessage"))
            .DeserializeKeyWithNewtonsoft()
            .DeserializeValueWithNewtonsoft()
            .HandleInboxWith<AdminCreateHandler>());
    }
}
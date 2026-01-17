using Application.Ports.ProducersPorts;
using Application.Ports.ProducersPorts.Events;
using Itmo.Dev.Platform.Kafka.Extensions;
using Itmo.Dev.Platform.Kafka.Producer;
using Presentation.Kafka.Producers.Keys;
using Presentation.Kafka.Producers.Values;

namespace Presentation.Kafka.Producers;

public class AdminProducer : IAdminProducer
{
    private readonly IKafkaMessageProducer<AdminCreatedMessageKey, AdminCreatedMessage> _adminCreatedProducer;
    private readonly IKafkaMessageProducer<BanChangedMessageKey, BanChangedMessage> _banChangedProducer;
    private readonly IKafkaMessageProducer<MakeRefundKeyMessage, MakeRefundMessage> _makeRefundProducer;

    public AdminProducer(
        IKafkaMessageProducer<AdminCreatedMessageKey, AdminCreatedMessage> adminCreatedProducer,
        IKafkaMessageProducer<BanChangedMessageKey, BanChangedMessage> banChangedProducer,
        IKafkaMessageProducer<MakeRefundKeyMessage, MakeRefundMessage> makeRefundProducer)
    {
        _adminCreatedProducer = adminCreatedProducer;
        _banChangedProducer = banChangedProducer;
        _makeRefundProducer = makeRefundProducer;
    }

    public async Task ProduceAsync(AdminCreatedEvent driverCreatedEvent, CancellationToken cancellationToken)
    {
        var key = new AdminCreatedMessageKey { AccountId = driverCreatedEvent.AccountId };
        var value = new AdminCreatedMessage { AccountId = driverCreatedEvent.AccountId, AdminId = driverCreatedEvent.AdminId };
        var kafkaMessage = new KafkaProducerMessage<AdminCreatedMessageKey, AdminCreatedMessage>(key, value);

        await _adminCreatedProducer.ProduceAsync(kafkaMessage, cancellationToken);
    }

    public async Task ProduceAsync(BanChangedEvent driverStatusChangedEvent, CancellationToken cancellationToken)
    {
        var key = new BanChangedMessageKey { AccountId = driverStatusChangedEvent.SubjectAccountId };
        var value = new BanChangedMessage
        {
            SubjectAccountId = driverStatusChangedEvent.SubjectAccountId,
            CreatedByAdminId = driverStatusChangedEvent.CreatedByAdminId,
            Status = driverStatusChangedEvent.Status,
        };
        var kafkaMessage = new KafkaProducerMessage<BanChangedMessageKey, BanChangedMessage>(key, value);

        await _banChangedProducer.ProduceAsync(kafkaMessage, cancellationToken);
    }

    public async Task ProduceAsync(MakeRefundEvent driverVehicleChangedEvent, CancellationToken cancellationToken)
    {
        var key = new MakeRefundKeyMessage { RideId = driverVehicleChangedEvent.RideId };
        var value = new MakeRefundMessage { RideId = driverVehicleChangedEvent.RideId };
        var kafkaMessage = new KafkaProducerMessage<MakeRefundKeyMessage, MakeRefundMessage>(key, value);

        await _makeRefundProducer.ProduceAsync(kafkaMessage, cancellationToken);
    }
}
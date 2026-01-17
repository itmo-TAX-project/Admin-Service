using Application.Ports.ProducersPorts.Events;

namespace Application.Ports.ProducersPorts;

public interface IAdminProducer
{
    Task ProduceAsync(AdminCreatedEvent driverCreatedEvent, CancellationToken cancellationToken);

    Task ProduceAsync(BanChangedEvent driverStatusChangedEvent, CancellationToken cancellationToken);

    Task ProduceAsync(MakeRefundEvent driverVehicleChangedEvent, CancellationToken cancellationToken);
}
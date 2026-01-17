namespace Application.Ports.ProducersPorts.Events;

public class MakeRefundEvent : IEventMessage
{
    public long RideId { get; set; }
}
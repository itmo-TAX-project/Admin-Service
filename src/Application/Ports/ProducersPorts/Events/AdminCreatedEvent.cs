namespace Application.Ports.ProducersPorts.Events;

public class AdminCreatedEvent : IEventMessage
{
    public long AdminId { get; set; }

    public long AccountId { get; set; }
}
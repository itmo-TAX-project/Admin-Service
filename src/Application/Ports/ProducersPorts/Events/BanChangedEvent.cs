using Application.DTO.Enums;

namespace Application.Ports.ProducersPorts.Events;

public class BanChangedEvent : IEventMessage
{
    public BanStatus Status { get; set; }

    public long SubjectAccountId { get; set; }

    public long CreatedByAdminId { get; set; }
}
using Application.DTO.Enums;

namespace Application.Kafka.Producers.MessageValues;

public class BanChangedMessage
{
    public BanStatus Status { get; set; }

    public long SubjectAccountId { get; set; }

    public long CreatedByAdminId { get; set; }
}
using Application.DTO.Enums;

namespace Presentation.Kafka.Producers.Values;

public class BanChangedMessage
{
    public BanStatus Status { get; set; }

    public long SubjectAccountId { get; set; }

    public long CreatedByAdminId { get; set; }
}
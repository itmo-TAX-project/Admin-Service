using Application.DTO.Enums;

namespace Application.Kafka.Producers.MessageValues;

public class RefundStatusChangedMessage
{
    public long RequestId { get; set; }

    public long AdminId { get; set; }

    public RefundRequestStatus RefundRequestStatus { get; set; }
}
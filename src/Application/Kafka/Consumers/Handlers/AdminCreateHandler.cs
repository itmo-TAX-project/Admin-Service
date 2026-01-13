using Application.DTO;
using Application.Kafka.Consumers.MessageValues;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Consumer;

namespace Application.Kafka.Consumers.Handlers;

public class AdminCreateHandler : IKafkaInboxHandler<long, AdminCreateMessage>
{
    private readonly IAdminService _adminService;

    public AdminCreateHandler(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async ValueTask HandleAsync(
        IEnumerable<IKafkaInboxMessage<long, AdminCreateMessage>> messages,
        CancellationToken cancellationToken)
    {
        foreach (IKafkaInboxMessage<long, AdminCreateMessage> message in messages)
        {
            AdminCreateMessage value = message.Value;
            var adminDto = new AdminDto()
            {
                AdminId = 0,
                AccountId = value.AccountId,
            };
            await _adminService.CreateAdminAsync(adminDto, cancellationToken);
        }
    }
}
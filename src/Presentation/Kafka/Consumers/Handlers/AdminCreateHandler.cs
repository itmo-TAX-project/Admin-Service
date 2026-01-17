using Application.DTO;
using Application.Kafka.Consumers.MessageValues;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Consumer;
using Presentation.Kafka.Consumers.Keys;

namespace Presentation.Kafka.Consumers.Handlers;

public class AdminCreateHandler : IKafkaInboxHandler<AdminCreateMessageKey, AdminCreateMessage>
{
    private readonly IAdminService _adminService;

    public AdminCreateHandler(IAdminService adminService)
    {
        _adminService = adminService;
    }

    public async ValueTask HandleAsync(
        IEnumerable<IKafkaInboxMessage<AdminCreateMessageKey, AdminCreateMessage>> messages,
        CancellationToken cancellationToken)
    {
        foreach (IKafkaInboxMessage<AdminCreateMessageKey, AdminCreateMessage> message in messages)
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
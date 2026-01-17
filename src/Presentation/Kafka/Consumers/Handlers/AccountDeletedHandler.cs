using Application.Kafka.Consumers.MessageValues;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Consumer;
using Presentation.Kafka.Consumers.Keys;

namespace Presentation.Kafka.Consumers.Handlers;

public class AccountDeletedHandler : IKafkaInboxHandler<AccountDeletedMessageKey, AccountDeletedMessage>
{
    private readonly IAccountDeleteService _accountDeleteService;

    public AccountDeletedHandler(IAccountDeleteService accountDeleteService)
    {
        _accountDeleteService = accountDeleteService;
    }

    public async ValueTask HandleAsync(
        IEnumerable<IKafkaInboxMessage<AccountDeletedMessageKey, AccountDeletedMessage>> messages,
        CancellationToken cancellationToken)
    {
        foreach (IKafkaInboxMessage<AccountDeletedMessageKey, AccountDeletedMessage> message in messages)
        {
            await _accountDeleteService.AccountDeleteAsync(message.Value.AccountId, cancellationToken);
        }
    }
}
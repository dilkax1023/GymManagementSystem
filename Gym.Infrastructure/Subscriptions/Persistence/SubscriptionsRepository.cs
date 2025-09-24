using Gym.Application.Common.Interfaces;
using Gym.Domain.SubscriptionAggregate;

namespace Gym.Infrastructure.Subscriptions.Persistance;

public class SubscriptionsRepository : ISubscriptionsRepository
{
    public Task AddSubscriptionsAsync(Subscription subscription)
    {
        throw new NotImplementedException();
    }
}
using ErrorOr;
using MediatR;
using Domain.SubscriptionAggregate;

namespace Gym.Application.Subscription.Commands.CreateSubscription;

public record CreateSubscriptionCommand(string SubscriptionType, Guid AdminId) : IRequest<ErrorOr<Subscription>>;
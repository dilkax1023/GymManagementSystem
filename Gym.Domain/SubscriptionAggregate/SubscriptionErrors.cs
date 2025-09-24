namespace Gym.Domain.SubscriptionAggregate;

public static partial class DomainErrors
{
    public static class Subscription
    {
        public static readonly Error GymAlreadyExists = Error.Unexpected("Subscription.GymAlreadyExists","You have already added this Gym");
        public static readonly Error MaxAllowedGymsExceeded = Error.Validation("Subscription.MaxAllowedGymsExceeded", "You cannot add more gyms than subscription allows");
    }
}
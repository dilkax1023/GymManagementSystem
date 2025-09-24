namespace Gym.Domain;

public class Subscription
{
    private readonly Guid _id;
    private readonly SubscriptionType _subscriptionType;
    private readonly List<Guid> _gymIds = [];
    private readonly Guid _adminId;
    private readonly int _maxAllowedGyms;

    public Subscription(SubscriptionType subscriptionType,Guid adminId, Guid? id = null)
    {
        _id = id ?? Guid.NewGuid();
        _subscriptionType = subscriptionType;
        _adminId = adminId;
        _maxAllowedGyms = GetMaxAllowedGyms();
    }

    public int GetMaxAllowedGyms() => _subscriptionType.Name switch
    {
        nameof(SubscriptionType.Free) => 1,
        nameof(SubscriptionType.Starter) => 1,
        nameof(SubscriptionType.Pro) => 2,
        _ => throw new InvalidOperationException()
    };

    public int GetMaxAllowedRooms() => _subscriptionType.Name switch
    {
        nameof(SubscriptionType.Free) => 1,
        nameof(SubscriptionType.Starter) => 3,
        nameof(SubscriptionType.Pro) => int.MaxValue,
        _ => throw new InvalidOperationException()
    };
    
    public int GetMaxDailySessions() => _subscriptionType.Name switch
    {
        nameof(SubscriptionType.Free) => 4,
        nameof(SubscriptionType.Starter) => int.MaxValue,
        nameof(SubscriptionType.Pro) => int.MaxValue,
        _ => throw new InvalidOperationException()
    };

    public ErrorOr<Success> AddGym(Gym gym)
    {
        if (_gymIds.Contains(gym.Id))
        {
            return DomainErrors.Subscription.GymAlreadyExists;
        }

        if (_gymIds.Count >= _maxAllowedGyms)
        {
            return DomainErrors.Subscription.MaxAllowedGymsExceeded;
        }
        
        _gymIds.Add(Guid.NewGuid());
        return Result.Success;
    }
}
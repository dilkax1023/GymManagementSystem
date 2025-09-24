namespace Gym.Domain;

public class Admin(Guid userId, Guid subscriptionId, Guid? id = null)
{
    private readonly Guid _id = id ?? Guid.NewGuid();
    private readonly Guid _userId = userId;
    private readonly Guid _subscriptionId = subscriptionId;
}
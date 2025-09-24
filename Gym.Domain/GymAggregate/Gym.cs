using ErrorOr;

namespace Gym.Domain;

public class Gym(int maxRooms, Guid subscriptionId, Guid? id = null)
{
    public Guid Id { get; } = id ?? Guid.NewGuid();
    private readonly Guid _subscriptionId = subscriptionId;
    private readonly List<Guid> _roomIds = [];
    private readonly int _maxRooms = maxRooms;
    
    public ErrorOr<Success> AddRoom(Guid roomId)
    {
        if (_roomIds.Count >= _maxRooms)
        {
            return DomainErrors.Gym.TooManyRooms;
        }

        if (_roomIds.Contains(roomId))
        {
            return DomainErrors.Gym.RoomAlreadyExists;
        }

        _roomIds.Add(roomId);
        return Result.Success;
    }
}
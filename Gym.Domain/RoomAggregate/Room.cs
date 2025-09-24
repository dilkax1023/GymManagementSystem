namespace Gym.Domain;

public class Room(int maxSessions, Guid gymId,Schedule? schedule = null, Guid? id = null)
{
    private readonly Guid _id = id ?? Guid.NewGuid();
    private readonly Guid _gymId = gymId;
    private readonly List<Guid> _sessionIds = [];
    private readonly Schedule _schedule = schedule ?? Schedule.Empty();

    public ErrorOr<Success> ScheduleSession(Session session)
    {
        if(_sessionIds.Contains(session.Id))   
        {
            return DomainErrors.Room.SessionAlreadyExists;
        }
        if (_sessionIds.Count >= maxSessions)
        {
            return DomainErrors.Room.NoMoreSessionsAvailable;
        }

        var addEventResult = _schedule.BookTimeSlot(session.Date, session.Time);

        if (addEventResult is { IsError: true, FirstError.Type: ErrorType.Conflict })
        {
            return DomainErrors.Room.CannotHaveTwoOrMoreOverlappingSessions;
        }
        _sessionIds.Add(session.Id);
        return Result.Success;
    }
}
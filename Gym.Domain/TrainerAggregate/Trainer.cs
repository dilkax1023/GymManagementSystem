namespace Gym.Domain;

public class Trainer(Guid userId, Schedule? schedule = null, Guid? id = null)
{
    private readonly Guid _id = id ?? Guid.NewGuid();
    private readonly Guid _userId = userId;
    private readonly List<Guid> _sessionIds = [];
    private readonly Schedule _schedule = schedule ?? Schedule.Empty();
    
    public ErrorOr<Success> ScheduleSession(Session session)
    {
        if (_sessionIds.Contains(session.Id))
        {
            return DomainErrors.Trainer.SessionAlreadyExists;
        }
        
        var addEventResult = _schedule.BookTimeSlot(session.Date, session.Time);
        
        if (addEventResult is { IsError: true, FirstError.Type: ErrorType.Conflict })
        {
            return DomainErrors.Trainer.CannotHaveTwoOrMoreOverlappingSessions;
        }
        
        _sessionIds.Add(session.Id);
        return Result.Success;
    }
}
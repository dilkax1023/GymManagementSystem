using Gym.Domain.Common;

namespace Gym.Domain;

public class Schedule(Dictionary<DateOnly, List<TimeRange>>? calender = null, Guid? id = null) : Entity<Guid>
{
    private readonly Dictionary<DateOnly, List<TimeRange>> _calender = calender ?? new Dictionary<DateOnly, List<TimeRange>>();
    public Guid Id { get; } = id ?? Guid.NewGuid();

    public static Schedule Empty() => new Schedule(id: Guid.Empty);

    internal bool CanBookTimeSlot(DateOnly date, TimeRange timeRange)
    {
        if (!_calender.TryGetValue(date, out var timeSlots))
        {
            return true;
        }
        return !timeSlots.Any(x => x.OverlapsWith(timeRange)); 
    }

    internal ErrorOr<Success> BookTimeSlot(DateOnly date, TimeRange timeRange)
    {
        if (!_calender.TryGetValue(date, out var timeSlots))
        {
            _calender[date] = [timeRange];
            return Result.Success;
        }

        if (timeSlots.Any(x => x.OverlapsWith(timeRange)))
        {
            return Error.Conflict();
        }
        timeSlots.Add(timeRange);
        return Result.Success;
    }

    internal ErrorOr<Success> RemoveFromSchedule(DateOnly date, TimeRange timeRange)
    {
        if (!_calender.TryGetValue(date, out var timeSlots) || !timeSlots.Contains(timeRange))
        {
            return Error.NotFound(description: "Time Slot not found");
        }

        if (!timeSlots.Remove(timeRange))
        {
            return Error.Unexpected();
        }
        
        return Result.Success;
    }
}
namespace Gym.Domain;

public class TimeRange
{
    public TimeOnly Start { get; init; }
    public TimeOnly End { get; init; }
    
    public TimeRange(TimeOnly start, TimeOnly end)
    {
        if (start >= end)
        {
            throw new ArgumentException("Start time must be earlier than end time.");
        }

        Start = start;
        End = end;
    }
    
    public bool OverlapsWith(TimeRange other)
    {
        return Start < other.End && End > other.Start;
    }
    
    public static ErrorOr<TimeRange> FromDateTimes(DateTime start, DateTime end)
    {
        if(start.Date != end.Date || start >= end)
        {
            return Error.Validation(
                code: "TimeRange.InvalidDateTimes",
                description: "Start and end times must be on the same date and start must be earlier than end.");
        }

        var startTime = TimeOnly.FromDateTime(start);
        var endTime = TimeOnly.FromDateTime(end);
        
        return new TimeRange(startTime, endTime);
    }
}
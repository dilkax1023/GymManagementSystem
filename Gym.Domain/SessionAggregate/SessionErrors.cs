namespace Gym.Domain.SessionAggregate;

public static partial class DomainErrors
{
    public static class Session
    {
        public static readonly Error NoMoreSpots = 
            Error.Validation(code: "Session.NoMoreSpots", description: "No more spots available for this session.");
        public static readonly Error AlreadyReserved = 
            Error.Validation(code: "Session.AlreadyReserved", description: "Participant already exists in this session.");
        public static readonly Error CancellationTooClose = 
            Error.Validation(code: "Session.CancellationTooClose", description: "Cancellation is too close to the session start time.");
        public static readonly Error NotFound =
            Error.NotFound(code: "Session.NotFound", description: "Participant is not found.");
    }
}
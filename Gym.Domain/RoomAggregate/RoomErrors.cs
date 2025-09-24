namespace Gym.Domain.RoomAggregate;

public static partial class DomainErrors
{
    public static class Room
    {
        public static readonly Error SessionAlreadyExists = Error.Validation(
            code: "Room.SessionAlreadyExists",
            description: "Session already exists in the room."
        );
        
        public static readonly Error NoMoreSessionsAvailable = Error.Validation(
            code: "Room.NoMoreSessionsAvailable",
            description: "No more sessions available in the room."
        );

        public static readonly Error CannotHaveTwoOrMoreOverlappingSessions = Error.Validation(
            code: "Room.CannotHaveTwoOrMoreOverlappingSessions",
            description: "Cannot have two or more overlapping sessions."
        );
    }
}
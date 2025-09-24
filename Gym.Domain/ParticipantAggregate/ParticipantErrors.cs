namespace Gym.Domain.ParticipantAggregate;

public static partial class DomainErrors
{
    public static class Participant
    {
        public static readonly Error SessionAlreadyExists = Error.Validation(
            code: "Participant.SessionAlreadyExists",
            description: "Session already exists for the participant."
        );

        public static readonly Error NoMoreSessionsAvailable = Error.Validation(
            code: "Participant.NoMoreSessionsAvailable",
            description: "No more sessions available for the participant."
        );

        public static readonly Error CannotHaveTwoOrMoreOverlappingSessions = Error.Validation(
            code: "Participant.CannotHaveTwoOrMoreOverlappingSessions",
            description: "Cannot have two or more overlapping sessions for the participant."
        );
    }
}
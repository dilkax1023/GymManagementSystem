namespace Gym.Domain.TrainerAggregate;

public static partial class DomainErrors
{
    public static class Trainer
    {
        public static readonly Error SessionAlreadyExists = Error.Unexpected(
            "Trainer.SessionAlreadyExists",
            "Session already exists in trainer's schedule.");
        
        public static readonly Error CannotHaveTwoOrMoreOverlappingSessions = Error.Validation(
            "Trainer.CannotHaveTwoOrMoreOverlappingSessions",
            "Trainer cannot have two or more overlapping sessions.");
    }
}
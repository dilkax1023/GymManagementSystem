namespace Gym.Domain.GymAggregate;

public static partial class DomainErrors
{
    public static class Gym
    {
        public static readonly Error TooManyRooms = 
            Error.Validation(code: "Gym.TooManyRooms", description: "Gym cannot have more rooms than subscription allows.");
        public static readonly Error RoomAlreadyExists = 
            Error.Validation(code: "Gym.RoomAlreadyExists", description: "Room already exists in the gym.");
    }
}
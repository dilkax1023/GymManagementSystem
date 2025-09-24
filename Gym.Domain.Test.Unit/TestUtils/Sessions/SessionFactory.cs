namespace Gym.Domain.Test.Unit.TestUtils.Session;

public static class SessionFactory
{
    public Session CreateSession(int maxParticipants)
    {
        return new Session(maxParticipants);
    }
}
using Gym.Domain.Common;

namespace Gym.Domain;

public class Reservation : Entity<Guid>
{
    public Guid ParticipantId { get; }

    public Reservation(Guid participantId, Guid? id = null)
    {
        ParticipantId = participantId;
        Id = id ?? Guid.NewGuid();
    }
}
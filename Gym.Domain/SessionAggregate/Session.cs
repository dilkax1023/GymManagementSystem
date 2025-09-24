using ErrorOr;

namespace Gym.Domain;

public class Session(Guid trainerId, int maxParticipants,  DateOnly date, TimeRange time, Guid? id = null)
{
   public Guid Id { get; } = id ?? Guid.NewGuid();
   public Guid TrainerId { get; } = trainerId;
   private readonly List<Reservation> _reservations = [];
   private readonly int _maxParticipants = maxParticipants;
   public DateOnly Date { get; } = date;
   public TimeRange Time { get; } = time;

   private const int MinCancellableHours = 24;

   public ErrorOr<Success> ReserveSpot(Participant participant)
   {
      if (_reservations.Count >= _maxParticipants)
      {
         return DomainErrors.Session.NoMoreSpots;
      }

      if (_reservations.Any(reservation => reservation.ParticipantId == participant.Id))
      {
         return DomainErrors.Session.AlreadyReserved;
      }
      
      var reservation = new Reservation(participant.Id);
      _reservations.Add(reservation);
      return Result.Success;
   }

   public ErrorOr<Success> CancelReservation(Guid participantId, IDateTimeProvider dateTimeProvider)
   {
      // check if the session start time is less that MinCancellableHours 
      if(IsTooCloseToSessionStart(dateTimeProvider.UtcNow))
      {
         return DomainErrors.Session.CancellationTooClose;
      }

      var reservation = _reservations.FirstOrDefault(r => r.ParticipantId == participantId);
      if (reservation is null)
      {
         return DomainErrors.Session.NotFound;
      }
      
      _reservations.Remove(reservation);
      return Result.Success;
   }

   private bool IsTooCloseToSessionStart(DateTime utcNow)
   {
      return Date.ToDateTime(Time.Start)
         .Subtract(utcNow)
         .TotalHours < MinCancellableHours; 
   }
}
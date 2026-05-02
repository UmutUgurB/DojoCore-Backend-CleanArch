using DojoCore.Domain.Common;
using DojoCore.Domain.Enums;

namespace DojoCore.Domain.Entities
{
    public class Booking : BaseEntity
    {
        public DateTime BookingDate { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Booked;
        public Guid MemberId { get; set; }
        public Member Member { get; set; } = null!;
        public Guid TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; } = null!;
        public DateTime? BookedAt { get; set; }
        public DateTime? CancelledAt { get; set; }
        public DateTime? AttendedAt { get; set; }   
    }
}

using DojoCore.Domain.Common;
using DojoCore.Domain.Enums;

namespace DojoCore.Domain.Entities
{
    public class TrainingSession : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public TrainingType Type { get; set; } 
        public MemberLevel Level { get; set; }
        public Guid CoachId { get; set; }
        public Coach Coach { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int Capacity { get; set; }   
        public bool IsActive { get; set; } = true;
        public List<Booking> Bookings { get; set; } = new ();
    }
}

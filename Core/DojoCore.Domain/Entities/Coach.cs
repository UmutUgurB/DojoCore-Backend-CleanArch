using DojoCore.Domain.Common;
using DojoCore.Domain.Enums;

namespace DojoCore.Domain.Entities
{
    public class Coach : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;    
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public DateTime? BirthDate { get; set; }
        public TrainingType Specialty { get; set; }
        public bool IsActive { get; set; } = true;
        public List<TrainingSession> TrainingSessions { get; set; } = new List<TrainingSession>();
    }
}

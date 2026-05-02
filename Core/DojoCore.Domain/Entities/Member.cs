using DojoCore.Domain.Common;
using DojoCore.Domain.Enums;

namespace DojoCore.Domain.Entities
{
    public class Member : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;    
            public string Email { get; set; } = string.Empty;
            public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public DateTime? BirthDate { get; set; }
        public MemberLevel Level { get; set; } = MemberLevel.Beginner;
        public bool IsActive { get; set; } = true;
        public List<Booking> Bookings { get; set; } = new List<Booking>();  

    }
}

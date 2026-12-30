using System.Collections.Generic;
using TruckTrack.Core.Enums;

namespace TruckTrack.Core.Entities
{
    public class User
    {
        // Primary Key
        public int Id { get; set; }

        // Foreign Key
        public int RoleId { get; set; }

        // Basic Information
        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        // Optional Information
        public string? PhotoUrl { get; set; }

        public string? LicenceNumber { get; set; }

        public DateOnly? LicenceExpiry { get; set; }

        // Account Status
        public bool IsActive { get; set; } = true;

        public bool MustChangePassword { get; set; } = true;

        // Navigation Property
        public Role Role { get; set; } = null!;
        public ICollection<Trip> DriverTrips { get; set; } = new List<Trip>();

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();

        public ICollection<Alert> HandledAlerts { get; set; } = new List<Alert>();

    }
}

namespace AeroOps.Api
{
    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Crew = "Crew";
        public const string Vendor = "Vendor";
        public const string Security = "Security";
        public const string Regulator = "Regulator";
    }

    public abstract class Entity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    }

    public abstract class RegionalEntity : Entity
    {
        public string AirportCode { get; set; } = "DEL";
        public string Region { get; set; } = "IN-NORTH";
    }

    public sealed class User : Entity
    {
        public string Email { get; set; } = "";
        public string PasswordHash { get; set; } = "";
        public string DisplayName { get; set; } = "";
        public string Role { get; set; } = Roles.Crew;
        public bool Active { get; set; } = true;
    }

    public sealed class CrewMember : RegionalEntity
    {
        public string EmployeeNumber { get; set; } = "";
        public string Name { get; set; } = "";
        public string Qualification { get; set; } = "CabinCrew";
        public DateTime LastDutyEndedUtc { get; set; } = DateTime.UtcNow.AddHours(-12);
    }

    public sealed class Vehicle : RegionalEntity
    {
        public string Registration { get; set; } = "";
        public int Capacity { get; set; } = 4;
        public Guid VendorId { get; set; }
    }

    public sealed class TransportAssignment : RegionalEntity
    {
        public Guid CrewMemberId { get; set; }
        public Guid VehicleId { get; set; }
        public DateTime PickupUtc { get; set; }
        public string Status { get; set; } = "Scheduled";
    }

    public sealed class EntryPass : RegionalEntity
    {
        public string PassNumber { get; set; } = Guid.NewGuid().ToString("N");
        public Guid HolderId { get; set; }
        public string HolderType { get; set; } = "Crew";
        public string AccessZones { get; set; } = "TERMINAL";
        public DateTime ValidFromUtc { get; set; }
        public DateTime ValidToUtc { get; set; }
        public DateTime? RevokedUtc { get; set; }
        public string QrTokenHash { get; set; } = "";
    }

    public sealed class HotelRoom : RegionalEntity
    {
        public Guid VendorId { get; set; }
        public string HotelName { get; set; } = "";
        public string RoomType { get; set; } = "Standard";
        public int TotalInventory { get; set; }
        public decimal NightlyRate { get; set; }
    }

    public sealed class HotelBooking : RegionalEntity
    {
        public Guid RoomId { get; set; }
        public Guid CrewMemberId { get; set; }
        public DateTime CheckInUtc { get; set; }
        public DateTime CheckOutUtc { get; set; }
        public string Status { get; set; } = "Confirmed";
    }

    public sealed class Flight : RegionalEntity
    {
        public string FlightNumber { get; set; } = "";
        public DateTime DepartureUtc { get; set; }
        public DateTime ArrivalUtc { get; set; }
        public string Gate { get; set; } = "";
        public int MinimumCrew { get; set; } = 4;
        public string Status { get; set; } = "Scheduled";
        public List<FlightCrew> Crew { get; set; } = [];
    }

    public sealed class FlightCrew
    {
        public Guid FlightId { get; set; }
        public Flight Flight { get; set; } = null!;
        public Guid CrewMemberId { get; set; }
        public CrewMember CrewMember { get; set; } = null!;
    }

    public sealed class Vendor : RegionalEntity
    {
        public string Name { get; set; } = "";
        public string Type { get; set; } = "Transport";
        public string ContractNumber { get; set; } = "";
        public decimal SlaTargetPercent { get; set; } = 95;
        public decimal CurrentSlaPercent { get; set; } = 100;
    }

    public sealed class AuditLog : RegionalEntity
    {
        public string Actor { get; set; } = "system";
        public string Action { get; set; } = "";
        public string EntityType { get; set; } = "";
        public string EntityId { get; set; } = "";
        public string Data { get; set; } = "{}";
    }

    public sealed class ComplianceAlert : RegionalEntity
    {
        public string Severity { get; set; } = "Warning";
        public string Category { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime? ResolvedUtc { get; set; }
    }
}

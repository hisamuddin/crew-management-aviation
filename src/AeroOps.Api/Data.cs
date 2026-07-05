using Microsoft.EntityFrameworkCore;

namespace AeroOps.Api
{
    public sealed class AeroDbContext(DbContextOptions<AeroDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<CrewMember> CrewMembers => Set<CrewMember>();
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<TransportAssignment> TransportAssignments => Set<TransportAssignment>();
        public DbSet<EntryPass> EntryPasses => Set<EntryPass>();
        public DbSet<HotelRoom> HotelRooms => Set<HotelRoom>();
        public DbSet<HotelBooking> HotelBookings => Set<HotelBooking>();
        public DbSet<Flight> Flights => Set<Flight>();
        public DbSet<Vendor> Vendors => Set<Vendor>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<ComplianceAlert> ComplianceAlerts => Set<ComplianceAlert>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>().HasIndex(x => x.Email).IsUnique();
            b.Entity<CrewMember>().HasIndex(x => x.EmployeeNumber).IsUnique();
            b.Entity<Vehicle>().HasIndex(x => x.Registration).IsUnique();
            b.Entity<EntryPass>().HasIndex(x => x.PassNumber).IsUnique();

            b.Entity<Flight>().HasIndex(x => new { x.AirportCode, x.FlightNumber, x.DepartureUtc });

            b.Entity<FlightCrew>().HasKey(x => new { x.FlightId, x.CrewMemberId });
            b.Entity<FlightCrew>()
                .HasOne(x => x.Flight)
                .WithMany(x => x.Crew)
                .HasForeignKey(x => x.FlightId);

            b.Entity<FlightCrew>()
                .HasOne(x => x.CrewMember)
                .WithMany()
                .HasForeignKey(x => x.CrewMemberId);

            b.Entity<HotelRoom>().Property(x => x.NightlyRate).HasPrecision(18, 2);
            b.Entity<Vendor>().Property(x => x.SlaTargetPercent).HasPrecision(5, 2);
            b.Entity<Vendor>().Property(x => x.CurrentSlaPercent).HasPrecision(5, 2);
        }
    }

    public static class SeedData
    {
        public static async Task Initialize(AeroDbContext db)
        {
            await db.Database.EnsureCreatedAsync();

            if (await db.Users.AnyAsync())
                return;

            var defaultUsers = new[]
            {
                ("admin@aeroops.local", "Operations Admin", Roles.Admin),
                ("crew@aeroops.local", "Flight Crew", Roles.Crew),
                ("vendor@aeroops.local", "Vendor Operator", Roles.Vendor),
                ("security@aeroops.local", "Airport Security", Roles.Security),
                ("regulator@aeroops.local", "Aviation Regulator", Roles.Regulator)
            };

            foreach (var (email, name, role) in defaultUsers)
            {
                db.Users.Add(new User
                {
                    Email = email,
                    DisplayName = name,
                    Role = role,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("ChangeMe123!")
                });
            }

            var vendor = new Vendor
            {
                Name = "SkyLink Mobility",
                Type = "Transport",
                ContractNumber = "TR-2026-001"
            };

            db.Vendors.Add(vendor);

            db.CrewMembers.AddRange(
                new CrewMember { EmployeeNumber = "CR001", Name = "Aarav Sharma", Qualification = "Captain" },
                new CrewMember { EmployeeNumber = "CR002", Name = "Maya Nair", Qualification = "CabinCrew" }
            );

            db.Vehicles.Add(new Vehicle
            {
                Registration = "DL01AB1234",
                Capacity = 8,
                VendorId = vendor.Id
            });

            await db.SaveChangesAsync();
        }
    }
}

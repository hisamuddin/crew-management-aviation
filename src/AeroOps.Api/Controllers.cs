using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AeroOps.Api
{
    // ---------------- AUTH ----------------
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController(AeroDbContext db, TokenService tokens) : ControllerBase
    {
        public record LoginRequest(string Email, string Password);

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest r)
        {
            var u = await db.Users.SingleOrDefaultAsync(x => x.Email == r.Email && x.Active);

            if (u is null || !BCrypt.Net.BCrypt.Verify(r.Password, u.PasswordHash))
                return Unauthorized(new { error = "Invalid credentials" });

            return Ok(new
            {
                token = tokens.Create(u),
                user = new { u.Id, u.Email, u.DisplayName, u.Role }
            });
        }
    }

    // ---------------- TRANSPORT ----------------
    [ApiController]
    [Authorize]
    [Route("api/transport")]
    public sealed class TransportController(AeroDbContext db, IEventPublisher events, AuditService audit) : ControllerBase
    {
        public record AssignRequest(Guid CrewMemberId, Guid VehicleId, DateTime PickupUtc, string AirportCode, string Region);

        [HttpGet("assignments")]
        public Task<List<TransportAssignment>> All() =>
            db.TransportAssignments.OrderByDescending(x => x.PickupUtc).Take(100).ToListAsync();

        [Authorize(Roles = Roles.Admin + "," + Roles.Vendor)]
        [HttpPost("assignments")]
        public async Task<IActionResult> Assign(AssignRequest r)
        {
            var crew = await db.CrewMembers.FindAsync(r.CrewMemberId)
                       ?? throw new BusinessException("Crew not found.");

            var vehicle = await db.Vehicles.FindAsync(r.VehicleId)
                          ?? throw new BusinessException("Vehicle not found.");

            BusinessRules.EnsureRest(crew, r.PickupUtc);
            await BusinessRules.EnsureCapacity(db, vehicle, r.PickupUtc);

            var a = new TransportAssignment
            {
                CrewMemberId = crew.Id,
                VehicleId = vehicle.Id,
                PickupUtc = r.PickupUtc,
                AirportCode = r.AirportCode,
                Region = r.Region
            };

            db.Add(a);
            await db.SaveChangesAsync();

            await events.Publish("crew.transport.assigned", a);
            await audit.Write("ASSIGN", "TransportAssignment", a.Id.ToString(), a, r.AirportCode, r.Region);

            return CreatedAtAction(nameof(All), new { id = a.Id }, a);
        }
    }

    // ---------------- PASSES ----------------
    [ApiController]
    [Authorize]
    [Route("api/passes")]
    public sealed class PassesController(AeroDbContext db, PassCache cache, AuditService audit) : ControllerBase
    {
        public record IssueRequest(Guid HolderId, string HolderType, string AccessZones,
                                   DateTime ValidFromUtc, DateTime ValidToUtc,
                                   string AirportCode, string Region);

        public record ValidateRequest(string PassNumber, string QrToken, string? BiometricProviderToken);

        [Authorize(Roles = Roles.Admin + "," + Roles.Security)]
        [HttpPost]
        public async Task<IActionResult> Issue(IssueRequest r)
        {
            if (r.ValidToUtc <= r.ValidFromUtc)
                throw new BusinessException("Invalid validity period.");

            var raw = Guid.NewGuid().ToString("N");

            var p = new EntryPass
            {
                HolderId = r.HolderId,
                HolderType = r.HolderType,
                AccessZones = r.AccessZones,
                ValidFromUtc = r.ValidFromUtc,
                ValidToUtc = r.ValidToUtc,
                QrTokenHash = PassCache.Hash(raw),
                AirportCode = r.AirportCode,
                Region = r.Region
            };

            db.Add(p);
            await db.SaveChangesAsync();

            await cache.Set(p);
            await audit.Write("ISSUE", "EntryPass", p.Id.ToString(), null, r.AirportCode, r.Region);

            return Ok(new { pass = p, qrToken = raw, barcodeValue = $"AERO:{p.PassNumber}:{raw}" });
        }

        [AllowAnonymous]
        [HttpPost("validate")]
        public async Task<IActionResult> Validate(ValidateRequest r)
        {
            var p = await cache.Get(r.PassNumber)
                    ?? await db.EntryPasses.SingleOrDefaultAsync(x => x.PassNumber == r.PassNumber);

            var valid = p is not null
                        && p.RevokedUtc is null
                        && p.ValidFromUtc <= DateTime.UtcNow
                        && p.ValidToUtc >= DateTime.UtcNow
                        && p.QrTokenHash == PassCache.Hash(r.QrToken);

            return Ok(new
            {
                valid,
                biometric = r.BiometricProviderToken is null ? "not-requested" : "provider-token-accepted",
                zones = valid ? p!.AccessZones : null
            });
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.Security)]
        [HttpPost("{id:guid}/revoke")]
        public async Task<IActionResult> Revoke(Guid id)
        {
            var p = await db.EntryPasses.FindAsync(id)
                    ?? throw new BusinessException("Pass not found.");

            p.RevokedUtc = DateTime.UtcNow;
            await db.SaveChangesAsync();

            await cache.Remove(p.PassNumber);
            await audit.Write("REVOKE", "EntryPass", id.ToString());

            return NoContent();
        }
    }

    // ---------------- FLIGHTS ----------------
    [ApiController]
    [Authorize]
    [Route("api/flights")]
    public sealed class FlightsController(AeroDbContext db, AuditService audit) : ControllerBase
    {
        public record CreateRequest(string FlightNumber, DateTime DepartureUtc, DateTime ArrivalUtc,
                                    string Gate, int MinimumCrew, string AirportCode, string Region,
                                    List<Guid> CrewIds);

        [HttpGet]
        public Task<List<Flight>> All() =>
            db.Flights.Include(x => x.Crew).ThenInclude(x => x.CrewMember)
              .OrderBy(x => x.DepartureUtc).Take(100).ToListAsync();

        [Authorize(Roles = Roles.Admin)]
        [HttpPost]
        public async Task<IActionResult> Create(CreateRequest r)
        {
            if (r.CrewIds.Distinct().Count() < r.MinimumCrew)
                throw new BusinessException("Minimum crew requirement is not met.");

            await BusinessRules.EnsureGateAvailable(db, r.AirportCode, r.Gate, r.DepartureUtc, r.ArrivalUtc);

            var existing = await db.CrewMembers.Where(x => r.CrewIds.Contains(x.Id)).ToListAsync();
            if (existing.Count != r.CrewIds.Distinct().Count())
                throw new BusinessException("One or more crew members do not exist.");

            foreach (var c in existing)
                BusinessRules.EnsureRest(c, r.DepartureUtc);

            var f = new Flight
            {
                FlightNumber = r.FlightNumber,
                DepartureUtc = r.DepartureUtc,
                ArrivalUtc = r.ArrivalUtc,
                Gate = r.Gate,
                MinimumCrew = r.MinimumCrew,
                AirportCode = r.AirportCode,
                Region = r.Region,
                Crew = existing.Select(c => new FlightCrew { CrewMemberId = c.Id }).ToList()
            };

            db.Add(f);
            await db.SaveChangesAsync();

            await audit.Write("CREATE", "Flight", f.Id.ToString(), f, r.AirportCode, r.Region);

            return Ok(f);
        }
    }

    // ---------------- HOTELS ----------------
    [ApiController]
    [Authorize]
    [Route("api/hotels")]
    public sealed class HotelsController(AeroDbContext db, AuditService audit) : ControllerBase
    {
        public record BookRequest(Guid RoomId, Guid CrewMemberId, DateTime CheckInUtc,
                                  DateTime CheckOutUtc, string AirportCode, string Region);

        [HttpGet("inventory")]
        public Task<List<HotelRoom>> Inventory() => db.HotelRooms.ToListAsync();

        [Authorize(Roles = Roles.Admin + "," + Roles.Crew)]
        [HttpPost("bookings")]
        public async Task<IActionResult> Book(BookRequest r)
        {
            if (r.CheckOutUtc <= r.CheckInUtc)
                throw new BusinessException("Invalid stay dates.");

            var room = await db.HotelRooms.FindAsync(r.RoomId)
                       ?? throw new BusinessException("Room inventory not found.");

            var used = await db.HotelBookings.CountAsync(x =>
                x.RoomId == r.RoomId &&
                x.Status == "Confirmed" &&
                x.CheckInUtc < r.CheckOutUtc &&
                x.CheckOutUtc > r.CheckInUtc);

            if (used >= room.TotalInventory)
                throw new BusinessException("No rooms available.");

            var b = new HotelBooking
            {
                RoomId = r.RoomId,
                CrewMemberId = r.CrewMemberId,
                CheckInUtc = r.CheckInUtc,
                CheckOutUtc = r.CheckOutUtc,
                AirportCode = r.AirportCode,
                Region = r.Region
            };

            db.Add(b);
            await db.SaveChangesAsync();

            await audit.Write("BOOK", "HotelBooking", b.Id.ToString(), b);

            return Ok(b);
        }

        [Authorize(Roles = Roles.Admin + "," + Roles.Crew)]
        [HttpPost("bookings/{id:guid}/cancel")]
        public async Task<IActionResult> Cancel(Guid id)
        {
            var b = await db.HotelBookings.FindAsync(id)
                    ?? throw new BusinessException("Booking not found.");

            if (b.CheckInUtc - DateTime.UtcNow < TimeSpan.FromHours(6))
                throw new BusinessException("Bookings cannot be cancelled within 6 hours of check-in.");

            b.Status = "Cancelled";
            await db.SaveChangesAsync();

            await audit.Write("CANCEL", "HotelBooking", id.ToString());

            return NoContent();
        }
    }

    // ---------------- VENDORS ----------------
    [ApiController]
    [Authorize]
    [Route("api/vendors")]
    public sealed class VendorsController(AeroDbContext db) : ControllerBase
    {
        [Authorize(Roles = Roles.Admin + "," + Roles.Vendor + "," + Roles.Regulator)]
        [HttpGet]
        public Task<List<Vendor>> All() => db.Vendors.OrderBy(x => x.Name).ToListAsync();

        [Authorize(Roles = Roles.Admin + "," + Roles.Vendor)]
        [HttpPut("{id:guid}/sla")]
        public async Task<IActionResult> Sla(Guid id, [FromBody] decimal value)
        {
            var v = await db.Vendors.FindAsync(id)
                    ?? throw new BusinessException("Vendor not found.");

            v.CurrentSlaPercent = value;

            if (value < v.SlaTargetPercent)
            {
                db.ComplianceAlerts.Add(new()
                {
                    Category = "SLA",
                    Severity = "High",
                    Message = $"{v.Name} SLA {value}% below target {v.SlaTargetPercent}%",
                    AirportCode = v.AirportCode,
                    Region = v.Region
                });
            }

            await db.SaveChangesAsync();
            return Ok(v);
        }
    }

    // ---------------- COMPLIANCE ----------------
    [ApiController]
    [Authorize(Roles = Roles.Admin + "," + Roles.Regulator)]
    [Route("api/compliance")]
    public sealed class ComplianceController(AeroDbContext db) : ControllerBase
    {
        [HttpGet("dashboard")]
        public async Task<object> Dashboard() => new
        {
            openAlerts = await db.ComplianceAlerts.CountAsync(x => x.ResolvedUtc == null),
            auditEvents24h = await db.AuditLogs.CountAsync(x => x.CreatedUtc > DateTime.UtcNow.AddDays(-1)),
            slaBreaches = await db.Vendors.CountAsync(x => x.CurrentSlaPercent < x.SlaTargetPercent),
            alerts = await db.ComplianceAlerts.Where(x => x.ResolvedUtc == null)
                                              .OrderByDescending(x => x.CreatedUtc)
                                              .Take(20)
                                              .ToListAsync()
        };

        [HttpGet("audit")]
        public Task<List<AuditLog>> Audit() =>
            db.AuditLogs.OrderByDescending(x => x.CreatedUtc).Take(200).ToListAsync();
    }

    // ---------------- DASHBOARD ----------------
    [ApiController]
    [Authorize]
    [Route("api/dashboard")]
    public sealed class DashboardController(AeroDbContext db) : ControllerBase
    {
        [HttpGet]
        public async Task<object> Get() => new
        {
            flights = await db.Flights.CountAsync(),
            crew = await db.CrewMembers.CountAsync(),
            activePasses = await db.EntryPasses.CountAsync(x => x.RevokedUtc == null && x.ValidToUtc > DateTime.UtcNow),
            transportAssignments = await db.TransportAssignments.CountAsync(x => x.Status != "Cancelled"),
            hotelBookings = await db.HotelBookings.CountAsync(x => x.Status == "Confirmed"),
            alerts = await db.ComplianceAlerts.CountAsync(x => x.ResolvedUtc == null)
        };
    }
}

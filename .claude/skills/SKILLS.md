# SKILLS Layer - AeroOps Reusable Patterns & Code Templates

## Skill: Primary Constructor Dependency Injection

**When to use**: Controllers, Services, Middleware that need DI

```csharp
// Pattern: public class Name(IService service, ICache cache) : BaseClass { }

// Example: API Controller
public class CrewController(ICrewService service, IEventPublisher eventPublisher) : ControllerBase
{
	[HttpGet("{id}")]
	public async Task<IActionResult> GetCrew(int id) 
		=> Ok(await service.GetCrewAsync(id));

	[HttpPost]
	public async Task<IActionResult> CreateCrew(CreateCrewDto dto)
	{
		var crew = await service.CreateCrewAsync(dto);
		await eventPublisher.PublishAsync(new CrewCreatedEvent(crew.Id));
		return CreatedAtAction(nameof(GetCrew), new { id = crew.Id }, crew);
	}
}

// Example: Service
public class CrewService(AeroDbContext db, IConnectionMultiplexer redis, IEventPublisher events) : ICrewService
{
	private readonly IDatabase _cache = redis.GetDatabase();

	public async Task<Crew> GetCrewAsync(int id)
	{
		var cacheKey = $"crew:{id}";
		var cached = await _cache.StringGetAsync(cacheKey);
		if (cached.HasValue)
			return JsonSerializer.Deserialize<Crew>(cached.ToString());

		var crew = await db.Crews.FindAsync(id);
		if (crew != null)
			await _cache.StringSetAsync(cacheKey, JsonSerializer.Serialize(crew), TimeSpan.FromHours(1));

		return crew;
	}
}
```

## Skill: EF Core Query Patterns

**When to use**: Data access, avoiding N+1 queries

```csharp
// ❌ Bad: N+1 query problem
var crews = await db.Crews.ToListAsync();
foreach (var crew in crews)
{
	var passes = crew.CrewPasses.ToList(); // Extra query per crew
}

// ✅ Good: Eager load with Include
var crews = await db.Crews
	.Include(c => c.CrewPasses)
	.Include(c => c.AuditLogs)
	.ToListAsync();

// ✅ Better: Filtered eager load
var activeCrew = await db.Crews
	.Where(c => c.IsActive)
	.Include(c => c.CrewPasses.Where(p => p.ExpiryDate > DateTime.UtcNow))
	.ToListAsync();
```

## Skill: Kafka Event Publishing

**When to use**: Async event distribution (crew updates, pass expirations, etc.)

```csharp
public interface IEventPublisher
{
	Task PublishAsync<T>(T @event) where T : class;
}

public class KafkaEventPublisher(IProducer<Null, string> producer) : IEventPublisher
{
	public async Task PublishAsync<T>(T @event) where T : class
	{
		var json = JsonSerializer.Serialize(@event);
		var topic = typeof(T).Name; // e.g., "CrewCreatedEvent"
		await producer.ProduceAsync(topic, new Message<Null, string> { Value = json });
	}
}

// Usage:
await eventPublisher.PublishAsync(new CrewCreatedEvent { CrewId = 123, CreatedAt = DateTime.UtcNow });
```

## Skill: Redis Caching Pattern

**When to use**: High-frequency reads (crew passes, token validation, etc.)

```csharp
public class PassCache(IConnectionMultiplexer redis)
{
	private readonly IDatabase _db = redis.GetDatabase();
	private const string KeyPrefix = "pass:";
	private static readonly TimeSpan CacheDuration = TimeSpan.FromHours(1);

	public async Task<CrewPass> GetAsync(string passId)
	{
		var key = $"{KeyPrefix}{passId}";
		var cached = await _db.StringGetAsync(key);
		return cached.HasValue ? JsonSerializer.Deserialize<CrewPass>(cached.ToString()) : null;
	}

	public async Task SetAsync(string passId, CrewPass pass)
	{
		var key = $"{KeyPrefix}{passId}";
		var json = JsonSerializer.Serialize(pass);
		await _db.StringSetAsync(key, json, CacheDuration);
	}

	public async Task InvalidateAsync(string passId)
	{
		var key = $"{KeyPrefix}{passId}";
		await _db.KeyDeleteAsync(key);
	}
}
```

## Skill: JWT Configuration & Token Generation

**When to use**: Authentication, user sessions

```csharp
// In Program.cs
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)
			)
		};
	});

// TokenService
public class TokenService(IConfiguration config)
{
	public string GenerateToken(User user)
	{
		var claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Email, user.Email),
			new Claim(ClaimTypes.Role, user.Role)
		};

		var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		var token = new JwtSecurityToken(
			issuer: config["Jwt:Issuer"],
			audience: config["Jwt:Audience"],
			claims: claims,
			expires: DateTime.UtcNow.AddHours(1),
			signingCredentials: creds
		);

		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}
```

## Skill: Error Handling & HTTP Response Mapping

**When to use**: Consistent error responses across API

```csharp
public class BusinessException(string message) : Exception(message);

public class ValidationException(string message) : Exception(message);

// In Program.cs Middleware
app.UseExceptionHandler(exceptionHandler =>
{
	exceptionHandler.Run(async context =>
	{
		var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

		context.Response.StatusCode = exception switch
		{
			BusinessException => StatusCodes.Status422UnprocessableEntity,
			ValidationException => StatusCodes.Status400BadRequest,
			KeyNotFoundException => StatusCodes.Status404NotFound,
			_ => StatusCodes.Status500InternalServerError
		};

		await context.Response.WriteAsJsonAsync(new
		{
			error = exception?.Message ?? "An unexpected error occurred"
		});
	});
});
```

## Skill: CORS Configuration

**When to use**: Frontend access to API

```csharp
// In Program.cs
builder.Services.AddCors(options =>
{
	options.AddPolicy("web", policy =>
	{
		var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() 
			?? new[] { "http://localhost:3000" };

		policy
			.WithOrigins(allowedOrigins)
			.AllowAnyHeader()
			.AllowAnyMethod()
			.AllowCredentials(); // If using cookies/auth headers
	});
});

app.UseCors("web");
```

## Skill: React Component with Axios API Call (TypeScript)

**When to use**: Frontend components fetching data from API

```typescript
// src/components/CrewList.tsx
import { useEffect, useState } from 'react';
import axios from 'axios';

interface Crew {
  id: number;
  name: string;
  role: string;
  isActive: boolean;
}

export function CrewList() {
  const [crews, setCrews] = useState<Crew[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
	const fetchCrews = async () => {
	  try {
		const response = await axios.get(`${import.meta.env.VITE_API_URL}/api/crews`);
		setCrews(response.data);
	  } catch (err) {
		setError(err instanceof Error ? err.message : 'Failed to fetch crews');
	  } finally {
		setLoading(false);
	  }
	};

	fetchCrews();
  }, []);

  if (loading) return <div>Loading...</div>;
  if (error) return <div>Error: {error}</div>;

  return (
	<div>
	  {crews.map(crew => (
		<div key={crew.id}>
		  <h3>{crew.name}</h3>
		  <p>Role: {crew.role}</p>
		  <p>Status: {crew.isActive ? 'Active' : 'Inactive'}</p>
		</div>
	  ))}
	</div>
  );
}
```

## Skill: Environment Configuration (Frontend)

**When to use**: Different API endpoints per environment

```typescript
// src/api.ts
const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000';

export const apiClient = axios.create({
  baseURL: API_URL,
  headers: {
	'Content-Type': 'application/json'
  }
});

// Add JWT token to requests
apiClient.interceptors.request.use(config => {
  const token = localStorage.getItem('token');
  if (token) {
	config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
```

---

**Skill Library**: Growing as patterns emerge  
**Contribution**: Add new `SKILL-*.md` files for emerging patterns

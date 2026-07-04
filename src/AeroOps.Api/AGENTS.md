# AeroOps Solution Architecture & Developer Guide

## Quick Overview
**AeroOps** is a crew management aviation system built on .NET 7 with a React/TypeScript frontend (Vite). It uses a reverse proxy gateway (YARP) to route requests to backend services, includes JWT authentication, Entity Framework Core data access, Kafka event publishing, and Redis caching.

---

## Solution Structure

```
AeroOps.sln (root)
├── src/
│   ├── AeroOps.Api/           (Backend API Service)
│   │   ├── Controllers.cs
│   │   ├── Services.cs
│   │   ├── Data.cs
│   │   ├── Program.cs
│   │   ├── AeroOps.Api.csproj
│   │   └── bin/Debug/net7.0/
│   │
│   ├── AeroOps.Gateway/       (YARP Reverse Proxy)
│   │   ├── Program.cs
│   │   ├── appsettings.json
│   │   ├── AeroOps.Gateway.csproj
│   │   └── bin/Debug/net7.0/
│   │
│   └── aeroops-web/           (React Frontend - Vite)
│       ├── src/
│       │   ├── main.tsx
│       │   ├── App.tsx
│       │   ├── api.ts
│       │   └── components/
│       ├── package.json
│       ├── vite.config.ts
│       ├── tsconfig.json
│       ├── Dockerfile
│       └── nginx.conf
```

---

## Dependency Graph

### Backend (.NET 7 Projects)

#### AeroOps.Api → Direct Dependencies
```
AeroOps.Api (net7.0)
├── Microsoft.AspNetCore.Authentication.JwtBearer (7.0.20)
├── Microsoft.EntityFrameworkCore.SqlServer (7.0.20)
├── Microsoft.EntityFrameworkCore.Design (7.0.20)
├── Confluent.Kafka (2.4.0)
├── StackExchange.Redis (2.8.0)
├── Swashbuckle.AspNetCore (6.5.0) [Swagger/OpenAPI]
├── prometheus-net.AspNetCore (8.2.1) [Metrics]
└── BCrypt.Net-Next (4.0.3) [Password Hashing]
```

#### AeroOps.Gateway → Direct Dependencies
```
AeroOps.Gateway (net7.0)
└── Yarp.ReverseProxy (2.1.0)
```

#### Runtime Service Dependencies (External)
```
├── SQL Server (Connection: builder.Configuration["SqlServer"])
├── Redis (Connection: builder.Configuration["Redis"])
└── Kafka Broker (Config: builder.Configuration["Kafka:BootstrapServers"])
```

### Frontend (Node.js/React)

#### aeroops-web → npm Dependencies
```
aeroops-web
├── React (^18.3.1)
├── React Router DOM (^6.23.1)
├── Axios (^1.7.2) [HTTP Client]
├── Material-UI (^5.15.20)
│   ├── @mui/material
│   ├── @mui/icons-material
│   ├── @emotion/react (^11.11.4)
│   └── @emotion/styled (^11.11.5)
├── TypeScript (^5.4.5)
├── Vite (^5.3.1) [Build Tool]
└── ESLint (dev)
```

---

## Service Architecture

### API Flow
```
Browser/Client
	↓
Gateway (YARP) :5000
	├─→ Routes to /api/* → API Service :5001
	├─→ Health checks
	└─→ Request forwarding/load balancing
	↓
AeroOps.Api :5001
	├─→ Authentication (JWT)
	├─→ Controllers (endpoints)
	├─→ Services (business logic)
	│   ├─→ AuditService
	│   ├─→ PassCache
	│   ├─→ TokenService
	│   └─→ IEventPublisher (KafkaEventPublisher)
	├─→ Database (SQL Server via EF Core)
	├─→ Caching (Redis via StackExchange.Redis)
	└─→ Event Publishing (Kafka)
```

---

## Key Features & Skills Map

| Feature | Technology | Files | Skill Level |
|---------|-----------|-------|------------|
| **Authentication** | JWT Bearer Tokens | Program.cs, Controllers.cs | Security |
| **API Documentation** | Swagger/OpenAPI | Program.cs (SwaggerDoc config) | API Design |
| **Database Access** | EF Core + SQL Server | Data.cs, Services.cs | Data Layer |
| **Caching** | Redis (StackExchange.Redis) | Services.cs, Program.cs | Performance |
| **Event Publishing** | Kafka (Confluent.Kafka) | Services.cs, Program.cs | Message Queues |
| **Reverse Proxy** | YARP (Yet Another Reverse Proxy) | Gateway/Program.cs | Infrastructure |
| **Frontend UI** | React + TypeScript + Vite | src/aeroops-web/ | Frontend |
| **Password Security** | BCrypt | Services.cs | Security |
| **Monitoring** | Prometheus Metrics | Program.cs (/metrics endpoint) | DevOps |

---

## Critical Configuration Points

### Program.cs (AeroOps.Api) - Key Configurations

```csharp
// 1. Database Connection
builder.Configuration.GetConnectionString("SqlServer")
// Expects: appsettings.json → ConnectionStrings:SqlServer

// 2. Redis Connection  
builder.Configuration.GetConnectionString("Redis")
// Expects: appsettings.json → ConnectionStrings:Redis

// 3. Kafka Bootstrap Servers
builder.Configuration["Kafka:BootstrapServers"]
// Expects: appsettings.json → Kafka:BootstrapServers

// 4. JWT Configuration
builder.Configuration["Jwt:Issuer"]
builder.Configuration["Jwt:Audience"]
builder.Configuration["Jwt:Key"]
// Expects: appsettings.json → Jwt section

// 5. CORS Allowed Origins
builder.Configuration.GetSection("AllowedOrigins").Get<string[]>()
// Defaults: ["http://localhost:3000"] if not configured
```

### Frontend Configuration

**src/aeroops-web/src/api.ts** - Axios base URL to backend:
```typescript
// Should point to Gateway or direct API
// Example: http://localhost:5000 (Gateway) or http://localhost:5001 (Direct API)
```

---

## Build & Run Checklist

### Prerequisites
- ✅ .NET 7 SDK (dotnet 7.x)
- ✅ Node.js 16+ (for frontend)
- ✅ Visual Studio 2026 (or VS Code)
- ✅ SQL Server (local or remote)
- ✅ Redis (local or remote)
- ✅ Kafka broker (optional, for event publishing)

### Backend Setup
```powershell
# Restore packages
dotnet restore "AeroOps.sln"

# Build
dotnet build "AeroOps.sln" -c Debug

# Run Gateway (default port 5000)
cd src/AeroOps.Gateway
dotnet run

# Run API in another terminal (default port 5001)
cd src/AeroOps.Api
dotnet run
```

### Frontend Setup
```powershell
# Install dependencies
cd src/aeroops-web
npm install

# Start dev server (port 3000)
npm run dev

# Build for production
npm run build
```

---

## C# Language Features Used

| Feature | Minimum Version | Usage |
|---------|-----------------|-------|
| Primary Constructors | C# 12.0 | Controllers.cs, Services.cs, Data.cs |
| Nullable Reference Types | C# 8.0+ | Enabled throughout (Nullable enable) |
| Implicit Usings | C# 10.0+ | Enabled throughout (ImplicitUsings enable) |
| Null-Coalescing `??` | C# 8.0+ | Configuration defaults |
| Target-Typed new() | C# 9.0+ | ProducerConfig initialization |

**Project Configuration**: Both `.csproj` files have `<LangVersion>12.0</LangVersion>` set to support primary constructors.

---

## Common Issues & Fixes

### Build Errors
| Error | Cause | Fix |
|-------|-------|-----|
| CS9058: Primary constructors not available | C# version too low | Set `<LangVersion>12.0</LangVersion>` in .csproj |
| CS0144: Cannot create instance of interface | Target-typed new() confusion | Use explicit type: `new ProducerConfig { ... }` |
| NETSDK1138: net7.0 out of support | SDK warning (non-blocking) | Plan upgrade to .NET 8 or later |

### Runtime Errors
| Error | Cause | Fix |
|-------|-------|-----|
| Connection refused (SQL Server) | Database not running | Start SQL Server or configure connection string |
| Connection refused (Redis) | Cache not running | Start Redis or configure connection string |
| Kafka broker unreachable | Kafka not running | Optional—disable if not needed, or start broker |
| CORS errors in browser | Frontend origin not allowed | Add frontend origin to `AllowedOrigins` config |

---

## Project File Structure

### AeroOps.Api.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
	<TargetFramework>net7.0</TargetFramework>
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>
	<LangVersion>12.0</LangVersion>
  </PropertyGroup>
  <!-- Package references for JWT, EF Core, Kafka, Redis, Swagger, Prometheus, BCrypt -->
</Project>
```

### AeroOps.Gateway.csproj
```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <PropertyGroup>
	<TargetFramework>net7.0</TargetFramework>
	<Nullable>enable</Nullable>
	<ImplicitUsings>enable</ImplicitUsings>
	<LangVersion>12.0</LangVersion>
  </PropertyGroup>
  <ItemGroup>
	<PackageReference Include="Yarp.ReverseProxy" Version="2.1.0" />
  </ItemGroup>
</Project>
```

---

## API Endpoints Summary

| Method | Endpoint | Purpose |
|--------|----------|---------|
| GET | `/health` | Health check endpoint (returns JSON with status) |
| GET | `/metrics` | Prometheus metrics endpoint |
| GET/POST/etc | `/api/*` | API controller endpoints (routed via Gateway) |
| GET | `/.well-known/openapi.json` | OpenAPI/Swagger schema |

---

## Frontend Routes & Components

| Route | Component | Purpose |
|-------|-----------|---------|
| `/` | App.tsx | Main application entry |
| `/*` | React Router handling | Client-side routing (react-router-dom v6) |

---

## Key Services (AeroOps.Api)

### AuditService
- Tracks user actions for compliance and audit logs.

### PassCache
- Caches crew pass/credential data using Redis.

### TokenService
- Manages JWT token generation and validation.

### IEventPublisher / KafkaEventPublisher
- Publishes domain events to Kafka broker for downstream subscribers.

---

## Development Workflow

1. **Edit code** → Controllers.cs, Services.cs, api.ts, App.tsx, etc.
2. **Build** → `dotnet build` (backend) or `npm run build` (frontend)
3. **Run locally** → `dotnet run` (backend) + `npm run dev` (frontend)
4. **Test** → Manual testing in browser or unit tests (if configured)
5. **Push** → Git commit/push to master branch

---

## Environment Variables / Configuration

Typically stored in `appsettings.json` (API) or environment files (Frontend):

### Backend (appsettings.json)
```json
{
  "ConnectionStrings": {
	"SqlServer": "Server=...;Database=AeroOps;...",
	"Redis": "localhost:6379"
  },
  "Kafka": {
	"BootstrapServers": "localhost:9092"
  },
  "Jwt": {
	"Issuer": "...",
	"Audience": "...",
	"Key": "..."
  },
  "AllowedOrigins": ["http://localhost:3000"]
}
```

### Frontend (Environment)
```env
VITE_API_URL=http://localhost:5000  # Gateway or direct API
```

---

## Useful Commands

```powershell
# Backend
dotnet restore "AeroOps.sln"                    # Restore NuGet packages
dotnet build "AeroOps.sln" -c Debug            # Build solution
dotnet run -p src/AeroOps.Api/AeroOps.Api.csproj # Run API
dotnet run -p src/AeroOps.Gateway/AeroOps.Gateway.csproj # Run Gateway

# Frontend
cd src/aeroops-web
npm install                                      # Install dependencies
npm run dev                                      # Start dev server
npm run build                                    # Build for production
npm run lint                                     # Run ESLint

# Docker (if needed)
docker build -f src/aeroops-web/Dockerfile -t aeroops-web .  # Build frontend image
docker run -p 3000:80 aeroops-web               # Run frontend container
```

---

## Troubleshooting Checklist

- [ ] .NET 7 SDK installed? (`dotnet --version`)
- [ ] Node.js installed? (`node --version`)
- [ ] SQL Server running and accessible?
- [ ] Redis running and accessible?
- [ ] Ports 5000, 5001, 3000 available (or configure in launchSettings.json)?
- [ ] appsettings.json has correct connection strings?
- [ ] Browser console for frontend errors (F12 → Console tab)?
- [ ] Network tab to check API calls and CORS issues?

---

## References & Documentation

- [.NET 7 Docs](https://learn.microsoft.com/en-us/dotnet/core/whats-new/dotnet-7)
- [Entity Framework Core](https://learn.microsoft.com/en-us/ef/core/)
- [YARP (Reverse Proxy)](https://microsoft.github.io/reverse-proxy/)
- [React Documentation](https://react.dev)
- [Vite Guide](https://vitejs.dev/guide/)
- [Confluent Kafka .NET Client](https://docs.confluent.io/kafka-clients/dotnet/current/overview.html)
- [StackExchange.Redis](https://stackexchange.github.io/StackExchange.Redis/)

---

## Contact & Support

For issues, questions, or feature requests, refer to the Git repository master branch or contact the development team.

---

**Last Updated**: After build success and frontend launch (localhost:3000)  
**Status**: ✅ Solution restored, built, and running  
**Next**: Configure appsettings.json with actual connection strings and run services

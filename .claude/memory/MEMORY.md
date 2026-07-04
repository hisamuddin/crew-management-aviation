# MEMORY Layer - AeroOps Preferences & Learnings

## Team Preferences & Rules

### Code Style
- **Language Version**: C# 12.0 (primary constructors enabled in both projects)
- **Null Safety**: `Nullable enable` across codebase
- **Implicit Usings**: Enabled (`ImplicitUsings enable`)
- **Naming**: PascalCase for public members, camelCase for local variables
- **Async**: Use async/await for I/O operations; prefer `Task` over `void`

### Architecture Patterns
- **Controllers**: Use primary constructors for dependency injection
  ```csharp
  public class MyController(IMyService service) : ControllerBase { }
  ```
- **Services**: Encapsulate business logic; use interfaces for abstraction
- **Data Access**: EF Core for queries; avoid raw SQL unless necessary
- **Caching**: Redis for distributed cache; PassCache service pattern
- **Events**: Kafka via IEventPublisher; async, fire-and-forget where appropriate

### Development Workflow
1. Edit locally, build with `dotnet build`, test in browser/Postman
2. Git commits should reference Jira tickets or feature names
3. Feature branches preferred; master is stable and deployable
4. Pull requests reviewed before merge

### Configuration Management
- **Secrets**: Never hardcode; use appsettings.json or environment variables
- **Environments**: Local (with defaults), Staging, Production
- **Connection Strings**: SQL Server, Redis, Kafka all configurable

### Performance & Monitoring
- **Caching Strategy**: Use Redis for frequently accessed data (crew passes, tokens)
- **Metrics**: Prometheus `/metrics` endpoint enabled; monitor key routes
- **Logging**: Structured logging (if SeriLog/NLog in use, else Console)
- **Database**: Eager load relations; avoid N+1 queries

### Testing
- **Unit Tests**: Services and business logic (if test projects exist)
- **Integration Tests**: API endpoints with real/mock database
- **Frontend**: Component tests with React Testing Library (if configured)
- **Feature Testing**: NEVER mark feature complete until ALL tests pass (see FEATURE_TESTING_CHECKLIST.md)
  - Terminal: Test API response, error handling, security
  - Browser: Test in Swagger, test component rendering
  - Verify: No console errors, CORS working, security enforced
  - Validate: Response times < 500ms, error messages user-friendly

### Feature Completion Workflow ⚠️ CRITICAL
Before marking ANY feature as "DONE":
1. ✅ Code compiles (`dotnet build`)
2. ✅ Services start without errors
3. ✅ Terminal test: API returns correct status codes
4. ✅ Terminal test: Error handling (4xx not 5xx)
5. ✅ Terminal test: Security (401 for missing auth)
6. ✅ Browser test: Swagger UI works
7. ✅ Browser test: Component renders
8. ✅ Browser test: No console errors (F12 → Console)
9. ✅ Browser test: CORS working
10. ✅ Database: Data persisted correctly
11. ✅ Code review: Follows conventions
12. ✅ Only then: Commit, push, create PR

See: `AGENTS.md` (Section: Feature Development & Testing Workflow)
See: `FEATURE_TESTING_CHECKLIST.md` (Quick reference with all tests)

## Known Issues & Workarounds
- **net7.0 EOL Warning**: Non-blocking; plan migration to .NET 8+ in next cycle
- **Primary Constructors**: Required C# 12.0; set `<LangVersion>12.0</LangVersion>` in .csproj
- **OneDrive Sync**: File locks possible; consider local copy for dev if issues arise
- **CORS**: Frontend at `http://localhost:3000`; ensure AllowedOrigins includes it

## Learned Preferences
- **Error Handling**: Explicit exception types (BusinessException for 422, etc.)
- **Health Checks**: `/health` endpoint returns JSON with status + UTC timestamp
- **Swagger**: Enabled; Bearer token support configured in OpenAPI schema
- **Frontend**: Vite (not Create React App); hot module replacement enabled

## Build State Memory
- ✅ Restore complete (4 warnings about net7.0, non-blocking)
- ✅ Build successful (Debug configuration)
- ✅ Frontend npm install complete (2 moderate/high vulnerabilities noted; npm audit fix available)
- ✅ Vite dev server running on `http://localhost:3000`

## Connection String Formats (Typical)
```
SqlServer: "Server=localhost;Database=AeroOps;Trusted_Connection=true;"
Redis: "localhost:6379"
Kafka: "localhost:9092"
```

## JWT Configuration Structure
```json
"Jwt": {
  "Issuer": "https://yourdomain.com",
  "Audience": "aeroops-api",
  "Key": "your-secret-key-min-32-chars"
}
```

---

**Memory Files**: Updated as new rules/preferences discovered  
**Next Update**: After first deployment or major architectural decision

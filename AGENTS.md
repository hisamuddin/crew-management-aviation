# AGENTS.md - AeroOps Full Stack Setup & Operations Guide

## Quick Overview
AeroOps is a crew management aviation system built on .NET 7 with a React/TypeScript frontend (Vite). It uses YARP reverse proxy gateway, JWT authentication, EF Core data access, Kafka events, and Redis caching.

## Running the Full Stack

### Prerequisites
- .NET 7 SDK installed
- SQL Server running on LAPTOP-NIJ2TH19
- Node.js 16+
- AeroOps database created
- Redis (optional)
- Kafka (optional)

### Quick Start

**Terminal 1 - Gateway:**
\\\powershell
cd src\AeroOps.Gateway
dotnet run
\\\

**Terminal 2 - API:**
\\\powershell
cd src\AeroOps.Api
dotnet run
\\\

**Terminal 3 - Frontend:**
\\\powershell
cd src\aeroops-web
npm run dev
\\\

## Service Ports

| Service | HTTP | HTTPS | Purpose |
|---------|------|-------|---------|
| Gateway | 52011 | 52009 | Reverse proxy |
| API | 52010 | 52008 | Business logic |
| Frontend | 3000 | N/A | React UI |

## Testing Connectivity

**Health Check:**
\\\powershell
\ = Invoke-WebRequest -Uri "http://localhost:52010/health" -UseBasicParsing
Write-Host \.Content
\\\

**Swagger UI:**
http://localhost:52010/swagger/index.html

**Frontend:**
http://localhost:3000

## Database Configuration

Connection String (appsettings.json):
\\\json
"SqlServer": "Server=LAPTOP-NIJ2TH19;Database=AeroOps;Integrated Security=true;TrustServerCertificate=True"
\\\

## Common Issues

1. **DB Connection Failed**: Verify SQL Server is running: \sqlcmd -S LAPTOP-NIJ2TH19 -E\
2. **Port Already in Use**: Kill process on port or use different port in launchSettings.json
3. **CORS Error**: Ensure AllowedOrigins includes http://localhost:3000
4. **Redis Error**: Optional - can be disabled in Program.cs if not needed
5. **Kafka Error**: Optional - can be disabled in Program.cs if not needed

## Dependency Graph

### Backend (.NET 7)
- JWT Authentication (7.0.20)
- EF Core SQL Server (7.0.20)
- Confluent.Kafka (2.4.0)
- StackExchange.Redis (2.8.0)
- Swashbuckle.AspNetCore (6.5.0)
- prometheus-net.AspNetCore (8.2.1)
- BCrypt.Net-Next (4.0.3)

### Frontend (Node.js)
- React (^18.3.1)
- React Router (^6.23.1)
- Material-UI (^5.15.20)
- Axios (^1.7.2)
- TypeScript (^5.4.5)
- Vite (^5.3.1)

## Automated Startup Script

Create \start-stack.ps1\:
\\\powershell
Write-Host "Starting AeroOps Stack..." -ForegroundColor Green
Start-Process powershell -ArgumentList "-NoExit", "-Command cd 'src\AeroOps.Gateway'; dotnet run"
Start-Process powershell -ArgumentList "-NoExit", "-Command cd 'src\AeroOps.Api'; dotnet run"
Start-Process powershell -ArgumentList "-NoExit", "-Command cd 'src\aeroops-web'; npm run dev"
Write-Host "Gateway: http://localhost:52011" -ForegroundColor Yellow
Write-Host "API: http://localhost:52010" -ForegroundColor Yellow
Write-Host "Frontend: http://localhost:3000" -ForegroundColor Yellow
\\\

## Build Commands

\\\powershell
dotnet build "AeroOps.sln" -c Debug
dotnet test "AeroOps.sln"
dotnet run -p src/AeroOps.Api/AeroOps.Api.csproj
\\\

## Frontend Commands

\\\powershell
cd src/aeroops-web
npm install
npm run dev
npm run build
npm run lint
\\\

## ⚡ Feature Development & Testing Workflow

**🔴 IMPORTANT**: Never mark a feature as "complete" until ALL tests and validations pass!

### Step 1: Code Implementation
- Write your code (Controller, Service, Component, etc.)
- Follow patterns from `.claude/skills/SKILLS.md`
- Follow conventions from `.claude/memory/MEMORY.md`
- Ensure no build errors: `dotnet build -c Debug`

### Step 2: Rebuild & Start Services
```powershell
# Rebuild
dotnet build "AeroOps.sln" -c Debug

# Terminal 1 - Restart Gateway (if needed)
cd src\AeroOps.Gateway
dotnet run

# Terminal 2 - Restart API (if needed)
cd src\AeroOps.Api
dotnet run

# Terminal 3 - Frontend (always running)
cd src\aeroops-web
npm run dev
```

### Step 3: Backend API Testing (IN THIS ORDER)

#### 3.1 - Terminal Test: Check API Response
```powershell
# Test health check first
$response = Invoke-WebRequest -Uri "http://localhost:52010/health" -UseBasicParsing
Write-Host $response.Content

# Test your new endpoint
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint" -UseBasicParsing
Write-Host $response.Content
$response.StatusCode  # Should be 200, 201, etc. (not 500)
```

✅ **Check**: Response status code is correct (200, 201, 400, etc.)

#### 3.2 - Terminal Test: Validate JSON Response
```powershell
# Parse JSON response
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint" -UseBasicParsing
$json = $response.Content | ConvertFrom-Json
Write-Host ($json | ConvertTo-Json -Depth 10)
```

✅ **Check**: JSON structure is valid and contains expected fields

#### 3.3 - Terminal Test: Error Handling
```powershell
# Test with invalid input
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint?id=999" -UseBasicParsing -ErrorAction SilentlyContinue
$response.StatusCode  # Should be 404 or 422, NOT 500
Write-Host $response.Content
```

✅ **Check**: Errors return proper status codes (400, 404, 422, etc.) with error messages

#### 3.4 - Terminal Test: Security Validation
```powershell
# Test without authentication (if endpoint requires auth)
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/protected-endpoint" -UseBasicParsing -ErrorAction SilentlyContinue
$response.StatusCode  # Should be 401 (Unauthorized)

# Test with invalid token
$headers = @{ "Authorization" = "Bearer invalid_token_here" }
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/protected-endpoint" -Headers $headers -UseBasicParsing -ErrorAction SilentlyContinue
$response.StatusCode  # Should be 401 (Unauthorized)
```

✅ **Check**: Protected endpoints reject requests without valid tokens

#### 3.5 - Terminal Test: Database Validation
```powershell
# Check that data was saved correctly
sqlcmd -S LAPTOP-NIJ2TH19 -E -Q "SELECT * FROM YourTable ORDER BY CreatedAt DESC"
```

✅ **Check**: Data persisted correctly in SQL Server

### Step 4: Browser Testing (API & Swagger)

#### 4.1 - Browser: Swagger UI Testing
1. Open: **http://localhost:52010/swagger/index.html**
2. Expand your new endpoint
3. Click "Try it out"
4. Enter test data
5. Click "Execute"

✅ **Check**:
- Endpoint appears in Swagger
- "Try it out" executes successfully
- Response code is correct
- Response body is valid JSON

#### 4.2 - Browser: Test with Different Inputs
1. In Swagger UI, test with:
   - Valid input
   - Invalid input (missing fields)
   - Boundary values (very large, very small)
   - Empty/null values

✅ **Check**: All error cases return proper 4xx status codes with clear error messages

#### 4.3 - Browser: CORS Validation
1. Open frontend: **http://localhost:3000**
2. Open DevTools: **F12 → Console tab**
3. Call your API endpoint from the browser console
4. Check for CORS errors

```javascript
// In browser console
fetch('http://localhost:52010/api/your-endpoint')
  .then(r => r.json())
  .then(d => console.log(d))
  .catch(e => console.error(e))
```

✅ **Check**: No CORS errors in console

### Step 5: Frontend Component Testing (React)

#### 5.1 - Browser: Component Renders
1. Open: **http://localhost:3000**
2. Navigate to your new component
3. Check browser console (F12 → Console)

✅ **Check**:
- Component loads without JavaScript errors
- UI renders as expected
- No red error messages in console

#### 5.2 - Browser: User Interactions
1. Interact with your component (click, type, scroll, etc.)
2. Watch Network tab (F12 → Network)
3. Verify API calls are made

✅ **Check**:
- User actions trigger correct API calls
- Network tab shows requests/responses
- Response status codes are 2xx (success)
- No failed requests (red X marks)

#### 5.3 - Browser: Error Handling
1. Intentionally break the API (stop the backend)
2. Try to use your component
3. Check for proper error message display

✅ **Check**: Component shows user-friendly error message (not a JavaScript crash)

#### 5.4 - Browser: Form Validation
1. Try to submit form with invalid data
2. Check for validation error messages

✅ **Check**: Form prevents invalid submission and shows helpful errors

### Step 6: Security Checklist

#### 6.1 - Authentication & Authorization
- [ ] Protected endpoints require valid JWT token
- [ ] Unauthenticated requests get 401 (Unauthorized)
- [ ] Invalid tokens get 401 (Unauthorized)
- [ ] User can only access their own data (not others')

#### 6.2 - Input Validation
- [ ] All inputs are validated (not null, not empty, correct type)
- [ ] Invalid inputs return 400 (Bad Request) with error message
- [ ] SQL injection attempts are prevented (use parameterized queries)
- [ ] XSS attempts are prevented (sanitize user input)

#### 6.3 - API Security
- [ ] CORS configured correctly (only allow frontend origin)
- [ ] Sensitive data is not logged
- [ ] Passwords/secrets are hashed (BCrypt)
- [ ] Rate limiting is in place (if applicable)
- [ ] API errors don't expose system details

#### 6.4 - Data Security
- [ ] Connection strings use Windows Authentication (not hardcoded passwords)
- [ ] Sensitive configuration is in environment variables, not code
- [ ] Passwords are stored with BCrypt, not plain text
- [ ] Database queries use parameterized queries (EF Core does this)

### Step 7: Performance & Optimization

#### 7.1 - API Response Time
```powershell
# Measure response time
$start = Get-Date
$response = Invoke-WebRequest -Uri "http://localhost:52010/api/your-endpoint" -UseBasicParsing
$end = Get-Date
($end - $start).TotalMilliseconds  # Should be < 500ms for most operations
```

✅ **Check**: Response time is acceptable (< 500ms for normal operations)

#### 7.2 - Check for N+1 Queries
1. Open SQL Server Profiler (or check API logs)
2. Call your endpoint
3. Count number of database queries

✅ **Check**: Number of queries matches expectations (should be minimal)

#### 7.3 - Browser DevTools: Performance
1. Open DevTools (F12 → Performance tab)
2. Interact with component
3. Look for long-running tasks

✅ **Check**: No JavaScript blocking (should take < 100ms)

### Step 8: Documentation & Code Review

#### 8.1 - Code Quality Checklist
- [ ] Code follows `.claude/memory/MEMORY.md` conventions
- [ ] Code uses patterns from `.claude/skills/SKILLS.md`
- [ ] No hardcoded values (use configuration)
- [ ] No console.log() statements left in code
- [ ] Comments explain "why", not "what"
- [ ] No dead code or commented-out code

#### 8.2 - API Documentation
- [ ] Endpoint has Swagger/XML comments
- [ ] Request/response models are documented
- [ ] Error responses are documented
- [ ] Authentication requirements are documented

#### 8.3 - Frontend Documentation
- [ ] Component props are typed (TypeScript)
- [ ] Component has JSDoc comments
- [ ] Complex logic is explained

### Step 9: Final Verification Checklist

Before marking feature as **COMPLETE**, verify ALL of these:

```
BACKEND API
===========
☑ Build succeeds (dotnet build -c Debug)
☑ API starts without errors (dotnet run)
☑ Health check returns 200 OK
☑ New endpoint works (returns correct status code)
☑ Error cases return proper 4xx status codes
☑ JSON responses are valid
☑ Swagger UI shows new endpoint
☑ Protected endpoints require authentication
☑ Invalid tokens get rejected (401)
☑ Database saves/retrieves data correctly
☑ No SQL errors in logs
☑ No unhandled exceptions in logs

FRONTEND
========
☑ npm run dev starts without errors
☑ http://localhost:3000 loads
☑ New component renders
☑ No JavaScript errors in console (F12 → Console)
☑ Component calls correct API endpoint
☑ API requests show in Network tab (F12 → Network)
☑ Responses are 2xx status codes
☑ Component displays API response correctly
☑ Error scenarios show user-friendly messages
☑ Form validation works (if applicable)

SECURITY
========
☑ Authentication is enforced (where needed)
☑ Input validation is working
☑ No sensitive data in logs
☑ No hardcoded passwords/secrets
☑ CORS errors don't occur
☑ Error messages don't expose system details
☑ SQL injection attempts are prevented

PERFORMANCE
===========
☑ API response time < 500ms
☑ Number of DB queries is minimal
☑ Frontend JavaScript execution < 100ms
☑ No memory leaks in browser console

CODE QUALITY
============
☑ Code follows team conventions
☑ Code uses established patterns
☑ No commented-out code
☑ No console.log() statements
☑ Comments explain "why"
☑ TypeScript types are correct
☑ No build warnings (except net7.0 EOL)
```

### Step 10: Mark Feature as COMPLETE ✅

Only after ALL checks above pass, you can:
1. Commit changes: `git commit -m "feat: Add new feature description"`
2. Push to branch: `git push origin feature-branch`
3. Create Pull Request
4. Mark feature as DONE in task tracker

---

## Status

✅ Full stack operational  
✅ Database connected (LAPTOP-NIJ2TH19)  
✅ API health check working  
✅ Swagger documentation ready  
✅ Frontend ready  
✅ Testing workflow documented  

## References

- .claude/CLAUDE.md - Project brief
- .claude/memory/MEMORY.md - Team preferences
- .claude/skills/SKILLS.md - Code patterns
- .claude/agents/AGENTS.md - Task handlers
- AGENTS.md - This file (for quick startup reference + feature testing)

---
Last Updated: After full stack startup and comprehensive testing workflow  
Status: All services running, tested, and feature development workflow defined

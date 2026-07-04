# Docker Setup & Local Testing Guide

## 📋 Prerequisites

Before starting with Docker, ensure you have:

- ✅ **Docker Desktop** installed (Windows/Mac) or Docker Engine + Docker Compose (Linux)
- ✅ **.NET 7 SDK** (for building the API/Gateway)
- ✅ **Node.js 18+** (for frontend)
- ✅ **Git** (to clone the repository)

### Install Docker
- **Windows/Mac**: https://www.docker.com/products/docker-desktop
- **Linux**: `sudo apt-get install docker-ce docker-compose-plugin`

---

## 🚀 Quick Start with Docker

### Step 1: Create Environment File

Copy `.env.example` to `.env`:
```powershell
Copy-Item .env.example .env
```

Edit `.env` and set your values:
```
SA_PASSWORD=AeroOps123!@#
JWT_KEY=your-super-secret-key-min-32-chars
GRAFANA_PASSWORD=admin
ASPNETCORE_ENVIRONMENT=Development
```

### Step 2: Build Docker Images

Build all three services:
```powershell
docker-compose build
```

This creates:
- `aeroops-api:latest`
- `aeroops-gateway:latest`
- `aeroops-frontend:latest`

### Step 3: Start All Services

Start the entire stack:
```powershell
docker-compose up
```

Or start in background:
```powershell
docker-compose up -d
```

Expected output:
```
✓ sqlserver is healthy
✓ redis is healthy
✓ kafka is healthy
✓ api is healthy
✓ gateway is healthy
✓ frontend is healthy
✓ prometheus is running
✓ grafana is running
```

---

## ✅ Testing the Local Docker Setup

### 1️⃣ Test SQL Server Connection

```powershell
# Connect to SQL Server
$connectionString = "Server=127.0.0.1,1433;Database=master;User Id=sa;Password=AeroOps123!@#;TrustServerCertificate=True"

# Install SQL Server module if not present
if (-not (Get-Module SqlServer -ListAvailable)) {
	Install-Module -Name SqlServer -Force -Scope CurrentUser
}

# Connect and run query
Invoke-SqlCmd -ConnectionString $connectionString -Query "SELECT @@VERSION"
```

Expected: Returns SQL Server version

### 2️⃣ Test Redis Connection

```powershell
# Connect to Redis
redis-cli -h 127.0.0.1 -p 6379 ping
```

Expected: `PONG`

### 3️⃣ Test Kafka Connection

```powershell
# List Kafka topics
docker exec aeroops-kafka bash -c "kafka-topics.sh --bootstrap-server localhost:9092 --list"
```

Expected: List of topics (empty if new)

### 4️⃣ Test API Health Check

```powershell
# Terminal test
Invoke-WebRequest -Uri "http://localhost:52010/health" -UseBasicParsing | Select-Object -ExpandProperty Content

# Browser test
# Open: http://localhost:52010/health
```

Expected:
```json
{"status":"healthy","utc":"2026-07-04T12:00:00Z"}
```

### 5️⃣ Test Swagger Documentation

```powershell
# Browser test
# Open: http://localhost:52010/swagger/index.html
```

Expected: Swagger UI loads with all endpoints documented

### 6️⃣ Test Frontend Application

```powershell
# Browser test
# Open: http://localhost:3000
```

Expected: React app loads without JavaScript errors

### 7️⃣ Test API from Frontend

```powershell
# Open browser DevTools (F12)
# Go to Console tab
# Run:
fetch('http://localhost:52010/api/health')
  .then(r => r.json())
  .then(d => console.log(d))
```

Expected: API response logged to console

### 8️⃣ Test Monitoring Stack

```powershell
# Prometheus: http://localhost:9090
# Grafana: http://localhost:3001 (admin/admin)
```

---

## 📊 Verify All Services

### Check Service Status

```powershell
# View all running containers
docker-compose ps

# Expected output:
# NAME                  STATUS
# aeroops-sqlserver     Up (healthy)
# aeroops-redis         Up (healthy)
# aeroops-kafka         Up
# aeroops-api           Up (healthy)
# aeroops-gateway       Up (healthy)
# aeroops-frontend      Up (healthy)
# aeroops-prometheus    Up
# aeroops-grafana       Up
```

### View Logs

```powershell
# View all logs
docker-compose logs

# View specific service logs
docker-compose logs api
docker-compose logs frontend
docker-compose logs gateway

# Follow logs in real-time
docker-compose logs -f api
```

### Check Network

```powershell
# List Docker networks
docker network ls

# Inspect aeroops network
docker network inspect aeroops-network
```

---

## 🔴 Troubleshooting

### Issue: Port Already in Use

```powershell
# Find what's using port 52010
netstat -ano | findstr :52010

# Kill the process
taskkill /PID <PID> /F

# Or change port in docker-compose.yml:
# "52010:80" → "52011:80"
```

### Issue: Container Won't Start

```powershell
# View container logs
docker-compose logs api

# Rebuild without cache
docker-compose build --no-cache

# Start again
docker-compose up
```

### Issue: Database Not Ready

```powershell
# Wait for SQL Server health check
docker-compose ps

# If sqlserver shows "unhealthy":
docker-compose logs sqlserver

# Restart SQL Server
docker-compose restart sqlserver
```

### Issue: API Can't Connect to Database

```powershell
# Check connection string in docker-compose.yml
# Should be: "Server=sqlserver,1433;Database=AeroOps;..."
# NOT: "Server=127.0.0.1,1433;..."

# Container names are resolved in Docker network
```

### Issue: Frontend Can't Connect to API

```powershell
# Check nginx.conf routing
# API should proxy to: http://api:80 (not localhost:52010)

# Rebuild frontend
docker-compose build frontend

# Restart frontend
docker-compose restart frontend
```

---

## 🛑 Stopping Services

### Stop All Services

```powershell
# Stop but keep containers
docker-compose stop

# Stop and remove containers
docker-compose down

# Stop and remove everything including volumes (WARNING: Deletes data!)
docker-compose down -v
```

### Stop Individual Service

```powershell
docker-compose stop api
docker-compose stop frontend
docker-compose stop gateway
```

---

## 🔄 Development Workflow with Docker

### Modify Backend Code (API/Gateway)

1. Edit code in `src/AeroOps.Api/` or `src/AeroOps.Gateway/`
2. Rebuild the image: `docker-compose build api` or `docker-compose build gateway`
3. Restart the service: `docker-compose up -d api` or `docker-compose up -d gateway`
4. Check logs: `docker-compose logs -f api`

### Modify Frontend Code (React)

1. Edit code in `src/aeroops-web/`
2. The dev build includes source maps for debugging
3. For production build: `docker-compose build frontend`
4. Restart: `docker-compose up -d frontend`

### Database Changes (Migrations)

1. Make changes to `DbContext` or migrations
2. Rebuild API: `docker-compose build api`
3. Restart: `docker-compose restart api`
4. EF Core migrations run automatically on startup

---

## 📈 Performance Tuning

### Increase Resources (if needed)

Edit `docker-compose.yml`:

```yaml
services:
  api:
	# ... existing config ...
	deploy:
	  resources:
		limits:
		  cpus: '2.0'
		  memory: 2G
		reservations:
		  cpus: '1.0'
		  memory: 1G
```

### Enable Docker BuildKit (faster builds)

```powershell
$env:DOCKER_BUILDKIT=1
docker-compose build --no-cache
```

---

## ✨ Useful Docker Commands

```powershell
# Build specific service
docker-compose build api

# Rebuild without cache
docker-compose build --no-cache api

# View images
docker images

# Remove unused images
docker image prune

# View running containers
docker ps

# Execute command in container
docker-compose exec api dotnet --version

# View resource usage
docker stats

# Clean up everything
docker system prune -a --volumes
```

---

## ✅ Next Steps After Local Docker Works

1. ✅ Test all endpoints thoroughly
2. ✅ Verify database persistence
3. ✅ Check monitoring (Prometheus + Grafana)
4. ✅ Document any custom ports/configs
5. ✅ Create GitHub Actions CI/CD pipeline
6. ✅ Set up Azure Container Registry
7. ✅ Deploy to Azure

---

## 📚 Additional Resources

- Docker Documentation: https://docs.docker.com/
- Docker Compose: https://docs.docker.com/compose/
- Multi-stage builds: https://docs.docker.com/build/building/multi-stage/
- .NET Docker images: https://hub.docker.com/_/microsoft-dotnet-aspnet/

---

**Status**: Docker setup documentation complete

Next: → Create GitHub Actions CI/CD pipeline

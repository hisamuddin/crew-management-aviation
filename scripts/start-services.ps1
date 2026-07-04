# Start development services via Docker Compose and wait for SQL Server readiness
param(
	[string]$ComposeFile = "docker-compose.yml",
	[int]$MaxRetries = 60
)

$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Push-Location (Resolve-Path "$root\..")

Write-Host "Starting services with docker compose ($ComposeFile)..."
# Use 'docker compose' if available; fall back to 'docker-compose'
$composeCmd = "docker compose"
if(-not (Get-Command -ErrorAction SilentlyContinue docker)) { Write-Error "Docker CLI not found. Install Docker Desktop and ensure 'docker' is on PATH."; exit 1 }

try { & $composeCmd -f $ComposeFile up -d } catch { & docker-compose -f $ComposeFile up -d }

# Wait for SQL Server to accept connections on localhost:1433
$attempt = 0
while($attempt -lt $MaxRetries) {
	$attempt++
	$res = Test-NetConnection -ComputerName 'localhost' -Port 1433 -WarningAction SilentlyContinue
	if($res.TcpTestSucceeded) { Write-Host "SQL Server is reachable on port 1433."; break }
	Write-Host "Waiting for SQL Server to become available... ($attempt/$MaxRetries)"
	Start-Sleep -Seconds 5
}

if($attempt -ge $MaxRetries) {
	Write-Error "SQL Server did not become ready within the expected time. Check 'docker ps' and container logs (docker logs aeroops-sql)."
	Pop-Location
	exit 1
}

Write-Host "All services started." 
Pop-Location

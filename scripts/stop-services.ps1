# Stop development services started by docker-compose
param([string]$ComposeFile = "docker-compose.yml")
$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
Push-Location (Resolve-Path "$root\..")
Write-Host "Stopping services..."
$composeCmd = "docker compose"
try { & $composeCmd -f $ComposeFile down -v } catch { & docker-compose -f $ComposeFile down -v }
Write-Host "Services stopped."
Pop-Location

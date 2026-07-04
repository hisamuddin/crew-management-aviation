#!/usr/bin/env pwsh
# Production Deployment Quick Start Script for AeroOps
# This script automates the entire Azure deployment process

param(
	[string]$Environment = "Production",
	[string]$ResourceGroup = "aeroops-rg",
	[string]$Location = "eastus",
	[string]$RegistryName = "aeroopsacr"
)

Write-Host "🚀 AeroOps Production Deployment Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan

# Step 1: Check Prerequisites
Write-Host "`n✓ Checking prerequisites..." -ForegroundColor Yellow

$prerequisites = @{
	'az' = 'Azure CLI'
	'docker' = 'Docker'
	'git' = 'Git'
}

$missingTools = @()
foreach ($tool in $prerequisites.Keys) {
	$version = & $tool --version 2>&1
	if ($LASTEXITCODE -eq 0) {
		Write-Host "  ✅ $($prerequisites[$tool])" -ForegroundColor Green
	} else {
		Write-Host "  ❌ $($prerequisites[$tool]) - NOT FOUND" -ForegroundColor Red
		$missingTools += $tool
	}
}

if ($missingTools.Count -gt 0) {
	Write-Host "`n❌ Missing required tools: $($missingTools -join ', ')" -ForegroundColor Red
	Write-Host "Please install the missing tools and try again." -ForegroundColor Red
	exit 1
}

# Step 2: Login to Azure
Write-Host "`n✓ Logging into Azure..." -ForegroundColor Yellow
az login | Out-Null

# Step 3: Create Resource Group
Write-Host "`n✓ Creating Resource Group: $ResourceGroup" -ForegroundColor Yellow
az group create `
	--name $ResourceGroup `
	--location $Location | Out-Null

# Step 4: Create Container Registry
Write-Host "`n✓ Creating Container Registry: $RegistryName" -ForegroundColor Yellow
$registry = az acr create `
	--resource-group $ResourceGroup `
	--name $RegistryName `
	--sku Standard | ConvertFrom-Json

Write-Host "  Registry URL: $($registry.loginServer)" -ForegroundColor Green

# Step 5: Get Registry Credentials
Write-Host "`n✓ Getting Registry Credentials" -ForegroundColor Yellow
$creds = az acr credential show `
	--resource-group $ResourceGroup `
	--name $RegistryName | ConvertFrom-Json

Write-Host "  Username: $($creds.username)" -ForegroundColor Green
Write-Host "  Password: *****" -ForegroundColor Green

# Step 6: Create App Service Plan
Write-Host "`n✓ Creating App Service Plan" -ForegroundColor Yellow
az appservice plan create `
	--name "aeroops-plan" `
	--resource-group $ResourceGroup `
	--sku B2 `
	--is-linux | Out-Null

# Step 7: Deploy API
Write-Host "`n✓ Deploying API Service" -ForegroundColor Yellow
az webapp create `
	--resource-group $ResourceGroup `
	--plan "aeroops-plan" `
	--name "aeroops-api" `
	--deployment-container-image-name "$($registry.loginServer)/aeroops-api:latest" | Out-Null

# Step 8: Configure Container Registry for API
Write-Host "`n✓ Configuring Container Registry for API" -ForegroundColor Yellow
az webapp config container set `
	--name "aeroops-api" `
	--resource-group $ResourceGroup `
	--docker-custom-image-name "$($registry.loginServer)/aeroops-api:latest" `
	--docker-registry-server-url "https://$($registry.loginServer)" `
	--docker-registry-server-user "$($creds.username)" `
	--docker-registry-server-password "$($creds.passwords[0].value)" | Out-Null

# Step 9: Create SQL Server and Database
Write-Host "`n✓ Creating SQL Server and Database" -ForegroundColor Yellow
$sqlPassword = -join ((65..90) + (97..122) + (48..57) | Get-Random -Count 16 | % {[char]$_}) + "!@#"

az sql server create `
	--name "aeroops-sqlserver" `
	--resource-group $ResourceGroup `
	--admin-user "sqladmin" `
	--admin-password $sqlPassword | Out-Null

az sql db create `
	--resource-group $ResourceGroup `
	--server "aeroops-sqlserver" `
	--name "AeroOps" | Out-Null

# Step 10: Allow Azure Services to Access Database
Write-Host "`n✓ Configuring Firewall Rules" -ForegroundColor Yellow
az sql server firewall-rule create `
	--resource-group $ResourceGroup `
	--server "aeroops-sqlserver" `
	--name "AllowAzureServices" `
	--start-ip-address "0.0.0.0" `
	--end-ip-address "0.0.0.0" | Out-Null

# Step 11: Get Connection String and Configure App
Write-Host "`n✓ Configuring Application Settings" -ForegroundColor Yellow
$connectionString = "Server=tcp:aeroops-sqlserver.database.windows.net,1433;Database=AeroOps;User ID=sqladmin;Password=$sqlPassword;Encrypt=true;Connection Timeout=30;"

az webapp config appsettings set `
	--resource-group $ResourceGroup `
	--name "aeroops-api" `
	--settings `
		"ASPNETCORE_ENVIRONMENT=$Environment" `
		"ConnectionStrings__SqlServer=$connectionString" | Out-Null

# Step 12: Deploy Gateway
Write-Host "`n✓ Deploying Gateway Service" -ForegroundColor Yellow
az webapp create `
	--resource-group $ResourceGroup `
	--plan "aeroops-plan" `
	--name "aeroops-gateway" `
	--deployment-container-image-name "$($registry.loginServer)/aeroops-gateway:latest" | Out-Null

az webapp config container set `
	--name "aeroops-gateway" `
	--resource-group $ResourceGroup `
	--docker-custom-image-name "$($registry.loginServer)/aeroops-gateway:latest" `
	--docker-registry-server-url "https://$($registry.loginServer)" `
	--docker-registry-server-user "$($creds.username)" `
	--docker-registry-server-password "$($creds.passwords[0].value)" | Out-Null

# Step 13: Deploy Frontend
Write-Host "`n✓ Deploying Frontend Service" -ForegroundColor Yellow
az webapp create `
	--resource-group $ResourceGroup `
	--plan "aeroops-plan" `
	--name "aeroops-frontend" `
	--deployment-container-image-name "$($registry.loginServer)/aeroops-frontend:latest" | Out-Null

az webapp config container set `
	--name "aeroops-frontend" `
	--resource-group $ResourceGroup `
	--docker-custom-image-name "$($registry.loginServer)/aeroops-frontend:latest" `
	--docker-registry-server-url "https://$($registry.loginServer)" `
	--docker-registry-server-user "$($creds.username)" `
	--docker-registry-server-password "$($creds.passwords[0].value)" | Out-Null

# Step 14: Create Application Insights
Write-Host "`n✓ Creating Application Insights" -ForegroundColor Yellow
az monitor app-insights component create `
	--app "aeroops-insights" `
	--location $Location `
	--resource-group $ResourceGroup `
	--application-type "web" | Out-Null

$insights = az monitor app-insights component show `
	--resource-group $ResourceGroup `
	--app "aeroops-insights" | ConvertFrom-Json

az webapp config appsettings set `
	--resource-group $ResourceGroup `
	--name "aeroops-api" `
	--settings "APPINSIGHTS_INSTRUMENTATION_KEY=$($insights.instrumentationKey)" | Out-Null

# Step 15: Display Results
Write-Host "`n" -ForegroundColor Green
Write-Host "✅ Deployment Complete!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green

$apiUrl = az webapp show --resource-group $ResourceGroup --name "aeroops-api" --query defaultHostName -o tsv
$frontendUrl = az webapp show --resource-group $ResourceGroup --name "aeroops-frontend" --query defaultHostName -o tsv

Write-Host "`n📋 Deployment Summary:" -ForegroundColor Cyan
Write-Host "  Resource Group: $ResourceGroup" -ForegroundColor White
Write-Host "  Location: $Location" -ForegroundColor White
Write-Host "`n🌐 Service URLs:" -ForegroundColor Cyan
Write-Host "  API: https://$apiUrl" -ForegroundColor Green
Write-Host "  Frontend: https://$frontendUrl" -ForegroundColor Green
Write-Host "`n🔐 Database:" -ForegroundColor Cyan
Write-Host "  Server: aeroops-sqlserver.database.windows.net" -ForegroundColor White
Write-Host "  Database: AeroOps" -ForegroundColor White
Write-Host "  Username: sqladmin" -ForegroundColor White
Write-Host "  Password: (saved - you set this)" -ForegroundColor White
Write-Host "`n📊 Monitoring:" -ForegroundColor Cyan
Write-Host "  Application Insights: aeroops-insights" -ForegroundColor Green
Write-Host "`n⏭️  Next Steps:" -ForegroundColor Cyan
Write-Host "  1. Configure GitHub Secrets with registry credentials" -ForegroundColor White
Write-Host "  2. Push images to Container Registry" -ForegroundColor White
Write-Host "  3. Monitor health at: https://portal.azure.com" -ForegroundColor White
Write-Host "  4. Set up auto-scaling" -ForegroundColor White
Write-Host "  5. Configure backup & disaster recovery" -ForegroundColor White

Write-Host "`n" -ForegroundColor Green

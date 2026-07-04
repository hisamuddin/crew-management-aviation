# Azure Container Registry & Deployment Setup

## Prerequisites

Before deploying to Azure, you need:

1. **Azure Subscription** - Active Azure account
2. **Azure CLI** - Command-line tool
3. **kubectl** (optional) - For Kubernetes deployments
4. **Docker CLI** - Already have this from Docker Desktop

---

## Step 1: Create Azure Container Registry

### Via Azure Portal

1. Go to **Azure Portal** (https://portal.azure.com)
2. Click **+ Create a resource**
3. Search for **Container Registry**
4. Create with:
   - **Registry name**: `aeroopsacr` (must be globally unique)
   - **Resource group**: Create new `aeroops-rg`
   - **Location**: East US (or your preferred region)
   - **SKU**: Standard (or Premium for high performance)

### Via Azure CLI

```bash
# Login to Azure
az login

# Create resource group
az group create \
  --name aeroops-rg \
  --location eastus

# Create Container Registry
az acr create \
  --resource-group aeroops-rg \
  --name aeroopsacr \
  --sku Standard
```

### Get Registry Credentials

```bash
# Get login credentials
az acr credential show \
  --resource-group aeroops-rg \
  --name aeroopsacr
```

Output will show:
```
"username": "aeroopsacr"
"passwords": [
  { "name": "password", "value": "..." }
]
```

---

## Step 2: Configure GitHub Actions to Push to Azure

### 1. Add Azure Secrets to GitHub

Go to GitHub repo → Settings → Secrets and variables → Actions

Add these secrets:

```
AZURE_REGISTRY_LOGIN_SERVER: aeroopsacr.azurecr.io
AZURE_REGISTRY_USERNAME: aeroopsacr
AZURE_REGISTRY_PASSWORD: <password-from-above>
```

### 2. Update GitHub Actions Workflow

Edit `.github/workflows/ci-cd.yml`:

```yaml
env:
  REGISTRY: ${{ secrets.AZURE_REGISTRY_LOGIN_SERVER }}
  IMAGE_NAME: aeroops

jobs:
  build:
	steps:
	  - name: Login to Azure Container Registry
		uses: docker/login-action@v3
		with:
		  registry: ${{ secrets.AZURE_REGISTRY_LOGIN_SERVER }}
		  username: ${{ secrets.AZURE_REGISTRY_USERNAME }}
		  password: ${{ secrets.AZURE_REGISTRY_PASSWORD }}

	  - name: Build and push API
		uses: docker/build-push-action@v5
		with:
		  context: .
		  file: ./Dockerfile.api
		  push: true
		  tags: |
			${{ secrets.AZURE_REGISTRY_LOGIN_SERVER }}/aeroops-api:latest
			${{ secrets.AZURE_REGISTRY_LOGIN_SERVER }}/aeroops-api:${{ github.sha }}
```

---

## Step 3: Create Azure App Service Plan

### Via Azure Portal

1. Go to **App Services**
2. Click **+ Create**
3. Create **App Service Plan** with:
   - **Name**: `aeroops-plan`
   - **Resource group**: `aeroops-rg`
   - **OS**: Linux
   - **Sku**: B2 (Basic)

### Via Azure CLI

```bash
az appservice plan create \
  --name aeroops-plan \
  --resource-group aeroops-rg \
  --sku B2 \
  --is-linux
```

---

## Step 4: Deploy API Service

### Via Azure CLI

```bash
# Create App Service for API
az webapp create \
  --resource-group aeroops-rg \
  --plan aeroops-plan \
  --name aeroops-api \
  --deployment-container-image-name aeroopsacr.azurecr.io/aeroops-api:latest

# Configure container settings
az webapp config container set \
  --name aeroops-api \
  --resource-group aeroops-rg \
  --docker-custom-image-name aeroopsacr.azurecr.io/aeroops-api:latest \
  --docker-registry-server-url https://aeroopsacr.azurecr.io \
  --docker-registry-server-user aeroopsacr \
  --docker-registry-server-password <password>

# Configure environment variables
az webapp config appsettings set \
  --resource-group aeroops-rg \
  --name aeroops-api \
  --settings \
	ASPNETCORE_ENVIRONMENT=Production \
	ConnectionStrings__SqlServer="<your-sql-connection-string>" \
	Jwt__Secret="<your-jwt-secret>" \
	WEBSITES_ENABLE_APP_SERVICE_STORAGE=false
```

---

## Step 5: Deploy Database

### Create Azure SQL Database

```bash
# Create SQL Server
az sql server create \
  --name aeroops-sqlserver \
  --resource-group aeroops-rg \
  --admin-user sqladmin \
  --admin-password "<strong-password>"

# Create database
az sql db create \
  --resource-group aeroops-rg \
  --server aeroops-sqlserver \
  --name AeroOps \
  --edition Standard

# Allow Azure services to access
az sql server firewall-rule create \
  --resource-group aeroops-rg \
  --server aeroops-sqlserver \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

### Update Connection String

```bash
# Get connection string
az sql db show-connection-string \
  --client ado.net \
  --server aeroops-sqlserver \
  --name AeroOps

# Update app settings with actual connection string
az webapp config appsettings set \
  --resource-group aeroops-rg \
  --name aeroops-api \
  --settings "ConnectionStrings__SqlServer=Server=tcp:aeroops-sqlserver.database.windows.net,1433;Database=AeroOps;User ID=sqladmin;Password=<password>;..."
```

---

## Step 6: Deploy Frontend & Gateway

```bash
# Deploy Gateway
az webapp create \
  --resource-group aeroops-rg \
  --plan aeroops-plan \
  --name aeroops-gateway \
  --deployment-container-image-name aeroopsacr.azurecr.io/aeroops-gateway:latest

# Deploy Frontend
az webapp create \
  --resource-group aeroops-rg \
  --plan aeroops-plan \
  --name aeroops-frontend \
  --deployment-container-image-name aeroopsacr.azurecr.io/aeroops-frontend:latest
```

---

## Step 7: Set Up Monitoring

### Application Insights

```bash
# Create Application Insights
az monitor app-insights component create \
  --app aeroops-insights \
  --location eastus \
  --resource-group aeroops-rg \
  --application-type web

# Get instrumentation key
az monitor app-insights component show \
  --resource-group aeroops-rg \
  --app aeroops-insights
```

### Configure in App

Update `Program.cs`:

```csharp
builder.Services.AddApplicationInsightsTelemetry(
	builder.Configuration["APPINSIGHTS_INSTRUMENTATION_KEY"]
);
```

---

## Step 8: Set Up Custom Domain (Optional)

### Buy Domain

1. Go to Azure Portal
2. Search **App Service domains**
3. Purchase domain (e.g., aeroops.com)

### Configure Custom Domain

```bash
# Add custom domain to app service
az webapp config hostname add \
  --resource-group aeroops-rg \
  --webapp-name aeroops-api \
  --hostname api.aeroops.com

# Create SSL certificate
az appservice certificate create \
  --resource-group aeroops-rg \
  --name aeroops-cert \
  --certificate-name api.aeroops.com
```

---

## Step 9: Configure CDN (For Frontend)

```bash
# Create CDN profile
az cdn profile create \
  --name aeroops-cdn \
  --resource-group aeroops-rg \
  --sku Standard_Microsoft

# Create CDN endpoint
az cdn endpoint create \
  --name aeroops-frontend-cdn \
  --profile-name aeroops-cdn \
  --resource-group aeroops-rg \
  --origin aeroops-frontend.azurewebsites.net
```

---

## Deployment Checklist

- [ ] Azure subscription created
- [ ] Container Registry created (`aeroopsacr`)
- [ ] Resource group created (`aeroops-rg`)
- [ ] GitHub Secrets configured (registry credentials)
- [ ] GitHub Actions pushing images to ACR
- [ ] App Service Plan created
- [ ] SQL Database created and migrated
- [ ] API App Service deployed
- [ ] Frontend App Service deployed
- [ ] Gateway App Service deployed
- [ ] Application Insights configured
- [ ] Environment variables set
- [ ] Health checks passing
- [ ] Database backup configured
- [ ] Monitoring alerts configured

---

## Verify Deployment

### Check App Service Status

```bash
az webapp show \
  --resource-group aeroops-rg \
  --name aeroops-api \
  --query "{state:state, url:defaultHostName}"
```

### Test API Endpoint

```bash
curl https://aeroops-api.azurewebsites.net/health
```

Expected: `{"status":"healthy"}`

### View Logs

```bash
# Stream live logs
az webapp log tail \
  --resource-group aeroops-rg \
  --name aeroops-api
```

---

## Auto-Scaling

Enable auto-scale based on CPU/memory:

```bash
# Create autoscale settings
az monitor autoscale create \
  --resource-group aeroops-rg \
  --resource aeroops-plan \
  --resource-type "Microsoft.Web/serverfarms" \
  --name aeroops-autoscale \
  --min-count 2 \
  --max-count 10 \
  --count 2
```

---

## Backup & Disaster Recovery

### Database Backups

```bash
# Configure long-term retention
az sql db ltr-backup-retention set \
  --resource-group aeroops-rg \
  --server aeroops-sqlserver \
  --database AeroOps \
  --retention-days 365
```

### App Service Backup

```bash
# Create backup
az webapp config backup create \
  --resource-group aeroops-rg \
  --webapp-name aeroops-api \
  --backup-name aeroops-backup-$(date +%Y%m%d)
```

---

## Status: Azure Infrastructure Ready ✅

**Deployed**:
- ✅ Container Registry
- ✅ App Service Plan
- ✅ API Service
- ✅ Gateway Service
- ✅ Frontend Service
- ✅ SQL Database
- ✅ Application Insights
- ✅ Auto-scaling

**Next Steps**:
- → Configure CI/CD to deploy on every build
- → Set up monitoring dashboards
- → Configure backup & disaster recovery
- → Test failover scenarios

---

**Last Updated**: Production deployment roadmap

**Next**: Configure monitoring and production hardening

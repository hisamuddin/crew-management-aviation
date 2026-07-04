# GitHub Actions CI/CD Pipeline Documentation

## Overview

The CI/CD pipeline automates:
- ✅ Code testing (API, Gateway, Frontend)
- ✅ Docker image building
- ✅ Security scanning
- ✅ Pushing to container registry

---

## Pipeline Stages

### Stage 1: Test (Automated Testing)

**Runs on**: Every push to main/develop/master, Pull Requests

**What it does**:
1. Sets up SQL Server and Redis test services
2. Restores .NET dependencies
3. Builds .NET projects in Release mode
4. Runs .NET unit tests
5. Builds frontend
6. Runs frontend tests
7. Checks code quality

**Success criteria**:
- ✅ All .NET projects build without errors
- ✅ All unit tests pass
- ✅ Frontend builds successfully
- ✅ No code quality issues

---

### Stage 2: Build (Docker Image Creation)

**Runs on**: After tests pass

**What it does**:
1. Sets up Docker Buildx
2. Logs into GitHub Container Registry
3. Builds API Docker image
4. Builds Gateway Docker image
5. Builds Frontend Docker image
6. Pushes images to registry (only on push, not PR)

**Success criteria**:
- ✅ All 3 images build successfully
- ✅ Images pushed to `ghcr.io/hisamuddin/crew-management-aviation`

---

### Stage 3: Security Scan

**Runs on**: After build completes

**What it does**:
1. Scans entire repository with Trivy
2. Finds vulnerabilities in dependencies
3. Uploads results to GitHub Security tab

**Success criteria**:
- ✅ No critical vulnerabilities found
- ⚠️ Warnings reviewed and documented

---

## Workflow Triggers

The pipeline runs:
- ✅ On every push to `main`, `develop`, or `master`
- ✅ On pull requests to `main`, `develop`, or `master`
- ✅ Can be manually triggered (GitHub Actions UI)

---

## Environment Variables

Set these in GitHub Secrets:
- `GITHUB_TOKEN`: Automatically provided (for Container Registry access)

Optional (for future Azure/Docker Hub deployment):
- `AZURE_CREDENTIALS`: Azure service principal
- `DOCKER_USERNAME`: Docker Hub username
- `DOCKER_PASSWORD`: Docker Hub token

---

## Setting Up GitHub Secrets

1. Go to your GitHub repo
2. Settings → Secrets and variables → Actions
3. Add required secrets:

```
GITHUB_TOKEN: Automatically available (don't set)
AZURE_SUBSCRIPTION_ID: Your Azure subscription ID
AZURE_RESOURCE_GROUP: aeroops-rg
```

---

## Viewing Pipeline Results

### In GitHub UI

1. Go to **Actions** tab in your repo
2. Click on the workflow run
3. View job results:
   - ✅ Test
   - ✅ Build
   - ✅ Security

### In GitHub CLI

```bash
# View recent workflows
gh run list

# View specific run details
gh run view <run-id>

# View logs
gh run view <run-id> --log
```

---

## Docker Images Built

After successful build, images are available at:

```
ghcr.io/hisamuddin/crew-management-aviation/api:branch-name
ghcr.io/hisamuddin/crew-management-aviation/gateway:branch-name
ghcr.io/hisamuddin/crew-management-aviation/frontend:branch-name
```

### Example: Deploy an Image Locally

```bash
# Login to GitHub Container Registry
docker login ghcr.io
# Username: <your-username>
# Password: <your-github-token>

# Pull image
docker pull ghcr.io/hisamuddin/crew-management-aviation/api:master

# Run it
docker run -p 8080:80 \
  -e ConnectionStrings__SqlServer="..." \
  ghcr.io/hisamuddin/crew-management-aviation/api:master
```

---

## Troubleshooting CI/CD

### Build Failed: Compilation Errors

1. Check the **Test** job output
2. Look for compilation errors in .NET build output
3. Fix errors locally and push again

### Build Failed: Test Failures

1. Check **Test** job → dotnet test output
2. Fix failing tests locally
3. Re-run tests locally before pushing

```bash
dotnet test AeroOps.sln -c Release
```

### Build Failed: Docker Build Failed

1. Check **Build** job → Docker build output
2. Ensure Dockerfile is valid
3. Test locally: `docker-compose build`

### Security Scan Warnings

1. Check **Security** job → Trivy results
2. Review vulnerabilities in GitHub Security tab
3. Update dependencies if needed:

```bash
# Check .NET vulnerabilities
dotnet list package --vulnerable

# Check npm vulnerabilities
npm audit
```

---

## Best Practices

### 1. Always Use Version Tags

```yaml
- uses: docker/build-push-action@v5
  # ✅ Good: Uses stable v5

- uses: docker/build-push-action@latest
  # ❌ Bad: Latest can break
```

### 2. Cache Docker Builds

```yaml
cache-from: type=gha
cache-to: type=gha,mode=max
```

This reduces build time by 70%.

### 3. Only Push on Push (Not PR)

```yaml
push: ${{ github.event_name == 'push' }}
```

This prevents accidental pushes from PRs.

### 4. Use Semantic Versioning

Add to git tag trigger:
```yaml
tags:
  type=semver,pattern={{version}}
  # v1.2.3 → ghcr.io/repo/image:1.2.3
```

---

## Next Steps: Deploy to Azure

After CI/CD is working, create Azure deployment:

```yaml
# Add to .github/workflows/ci-cd.yml
deploy-to-azure:
  needs: [test, build, security]
  runs-on: ubuntu-latest

  steps:
	- name: Deploy to Azure Container Instances
	  # ... deployment script
```

---

## Monitoring Pipeline

### GitHub Actions Status Checks

1. Go to your repo
2. README.md shows build status badge:

```markdown
[![CI/CD Pipeline](https://github.com/hisamuddin/crew-management-aviation/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/hisamuddin/crew-management-aviation/actions)
```

### Email Notifications

Enable in GitHub Settings:
1. Settings → Notifications
2. Enable "Workflow notifications"

### Slack Notifications (Optional)

Add step to CI/CD:
```yaml
- name: Notify Slack
  uses: slackapi/slack-github-action@v1
  with:
	webhook-url: ${{ secrets.SLACK_WEBHOOK }}
	payload: |
	  {
		"text": "Build ${{ job.status }}"
	  }
```

---

## Performance Tips

### Reduce Build Time

1. **Use cached Docker layers**:
```dockerfile
# Good: Layers that change rarely first
COPY package*.json ./
RUN npm install
COPY . .
```

2. **Cache in GitHub Actions**:
```yaml
cache-from: type=gha
cache-to: type=gha,mode=max
```

3. **Parallel jobs**:
```yaml
test:
  # Runs in parallel with other jobs
gateway-test:
  # Runs independently
```

### Reduce Test Time

1. Run only affected tests
2. Use test parallelization
3. Cache test databases

---

## Security Best Practices

1. **Never commit secrets**: Use GitHub Secrets
2. **Scan regularly**: Trivy runs on every build
3. **Review dependencies**: Check npm audit and dotnet package vulnerabilities
4. **Use HTTPS only**: All registry connections use HTTPS
5. **Least privileges**: Use limited-scope GitHub tokens

---

## Status: CI/CD Pipeline Complete ✅

**What's Automated**:
- ✅ Testing
- ✅ Building
- ✅ Security scanning
- ✅ Publishing to GitHub Container Registry

**Next Steps**:
- → Set up Azure deployment
- → Configure Slack notifications
- → Set up branch protection rules

---

**Last Updated**: Production deployment roadmap execution

**Next**: Azure deployment setup

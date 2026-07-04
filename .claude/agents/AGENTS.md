# AGENTS Layer - Specialized Task Handlers

## Agent: DevOps Engineer

**Role**: Deployment, infrastructure, CI/CD, docker, kubernetes

**Tasks**:
- Configure docker-compose for local development (SQL Server, Redis, Kafka)
- Set up GitHub Actions / Azure Pipelines for CI/CD
- Manage environment-specific appsettings (local, staging, prod)
- Database migrations with EF Core
- Health checks and monitoring setup

**Skills Required**:
- Docker, Kubernetes
- CI/CD platforms (GitHub Actions, Azure DevOps, Jenkins)
- SQL Server administration
- Infrastructure as Code (Terraform, Bicep)

**When to Delegate**:
- "Set up docker-compose for the full stack"
- "Configure GitHub Actions for build & deploy"
- "Run EF Core migrations on staging"
- "Set up Prometheus/Grafana monitoring"

---

## Agent: Backend (C# / .NET) Developer

**Role**: API development, business logic, data layer

**Tasks**:
- Implement new API endpoints
- Refactor services and business logic
- Optimize database queries
- Handle authentication/authorization
- Integrate Kafka event publishing
- Cache optimization with Redis

**Skills Required**:
- C# 12.0, async/await patterns
- Entity Framework Core
- RESTful API design
- Kafka producer/consumer
- Redis caching strategies

**When to Delegate**:
- "Add crew validation to CrewService"
- "Optimize the N+1 query in GetCrewWithPasses"
- "Publish a CrewPassExpiredEvent to Kafka"
- "Cache this query result in Redis for 1 hour"

---

## Agent: Frontend (React / TypeScript) Developer

**Role**: UI/UX, component development, state management

**Tasks**:
- Build React components with TypeScript
- Integrate API calls with axios
- Implement routing with react-router
- Style with Material-UI
- Handle form validation and user feedback
- Environment configuration for different endpoints

**Skills Required**:
- React 18+, TypeScript
- React Router v6
- Material-UI components
- Axios for HTTP
- Vite build tool

**When to Delegate**:
- "Create a CrewList component that fetches from /api/crews"
- "Add form validation to the crew registration page"
- "Set up API error handling and user notifications"
- "Optimize component re-renders using React.memo"

---

## Agent: QA / Testing Engineer

**Role**: Test strategy, automation, quality assurance

**Tasks**:
- Write unit tests for services
- Integration tests for API endpoints
- Frontend component tests
- Load/performance testing
- Regression testing before releases

**Skills Required**:
- xUnit, NUnit (backend)
- React Testing Library (frontend)
- Postman / REST clients
- Performance profiling tools
- Test automation frameworks

**When to Delegate**:
- "Write unit tests for CrewService methods"
- "Create integration tests for the /api/crews endpoint"
- "Test CORS configuration with different origins"
- "Load test the API with 1000 concurrent requests"

---

## Agent: Security Engineer

**Role**: Authentication, authorization, vulnerability scanning, secrets management

**Tasks**:
- Review JWT configuration
- Implement role-based access control (RBAC)
- Security audit of external dependencies
- Secrets management (environment variables, Key Vault)
- HTTPS/TLS configuration
- SQL injection prevention (EF Core parameterization)

**Skills Required**:
- OAuth2, JWT, SAML
- OWASP Top 10 knowledge
- Dependency vulnerability scanning
- Azure Key Vault / HashiCorp Vault
- Network security

**When to Delegate**:
- "Review JWT token expiration and refresh strategy"
- "Audit npm packages for security vulnerabilities"
- "Implement role-based authorization in the API"
- "Set up Azure Key Vault for secrets"

---

## Agent: Performance / Profiler

**Role**: Performance optimization, bottleneck identification, benchmarking

**Tasks**:
- Profile API endpoints for slow queries
- Identify N+1 query problems
- Optimize Redis cache strategy
- Benchmark database operations
- Monitor Prometheus metrics
- Memory leak detection

**Skills Required**:
- .NET profiling tools (dotTrace, PerfView)
- Database query analysis
- Load testing (Apache JMeter, k6)
- Prometheus monitoring
- Flame graphs and call stacks

**When to Delegate**:
- "Profile the GetCrewWithPasses endpoint and identify bottlenecks"
- "Benchmark Redis cache hit rates"
- "Analyze Prometheus metrics for slow endpoints"
- "Load test with 5000 concurrent users"

---

## Agent: Documentation Writer

**Role**: API docs, architecture diagrams, README updates, knowledge base

**Tasks**:
- Update README with new features
- Generate OpenAPI/Swagger documentation
- Create architecture diagrams
- Write deployment guides
- Maintain knowledge base / runbooks

**Skills Required**:
- Markdown, Swagger/OpenAPI
- Diagrams (draw.io, PlantUML, Mermaid)
- Technical writing
- Git documentation workflow

**When to Delegate**:
- "Update README with new crew API endpoints"
- "Create a deployment runbook for production"
- "Generate an architecture diagram showing data flow"
- "Document the Kafka event model"

---

## Agent: Database Administrator (DBA)

**Role**: Database schema, migrations, optimization, backup/restore

**Tasks**:
- Design database schema and relationships
- Create and review EF Core migrations
- Monitor database performance
- Backup and disaster recovery procedures
- Data archival strategies

**Skills Required**:
- SQL Server T-SQL
- Entity Framework Core migrations
- Database normalization
- Query optimization
- Backup/restore procedures

**When to Delegate**:
- "Design the Crew, CrewPass, and AuditLog tables"
- "Review this EF Core migration for performance"
- "Create indexes on frequently queried columns"
- "Set up automated daily backups"

---

## Agent: Release Manager

**Role**: Release planning, version management, deployment coordination

**Tasks**:
- Coordinate releases across backend/frontend
- Semantic versioning (major.minor.patch)
- Release notes and changelog management
- Rollback procedures
- Staged rollout (canary, blue-green)

**Skills Required**:
- Git workflow and tagging
- Semantic versioning
- Release automation
- Rollback strategies
- Communication/coordination

**When to Delegate**:
- "Prepare release v1.2.0 with breaking API changes"
- "Create a rollback plan for the database migration"
- "Coordinate backend and frontend releases"
- "Generate release notes for stakeholders"

---

## How to Use This Layer

1. **Identify the task** → Which agent is best suited?
2. **Delegate explicitly** → "Agent: Backend Developer, implement CrewService validation"
3. **Provide context** → Link to relevant SKILLS.md or MEMORY.md
4. **Review output** → Ensure it matches team patterns and standards

**Cross-Agent Collaboration**:
- Backend + QA: New endpoint needs tests
- Frontend + Backend: API contract changes
- DevOps + Security: Secrets management for deployment
- Performance + Backend: Query optimization

---

**Agent Registry**: Updated as team roles/needs evolve  
**Next Addition**: Add agents for specific domains (aviation domain expert, compliance specialist)

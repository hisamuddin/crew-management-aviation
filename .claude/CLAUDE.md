# CLAUDE.md - AeroOps Project Brief

## Business Overview
**AeroOps** is a crew management system for aviation operations. It manages crew scheduling, pass validation, compliance audits, and event-driven notifications for an airline or aviation service provider.

## Project Voice & Culture
- **Tone**: Professional, technical, aviation-focused
- **Style**: Clean code, performance-oriented, production-ready
- **Team Size**: Small to medium; collaborative on architecture decisions
- **Decision Framework**: Favor clarity over cleverness; document assumptions

## How I Work With This Project
1. Read this brief first every session.
2. Check `/memory/` for learned preferences and rules.
3. Look up relevant `SKILL.md` files in `/skills/` before suggesting code.
4. Use agents from `/agents/` to delegate specialized tasks.
5. Update memory/preferences as the team teaches me.

## Key Workflows
- **Local Development**: dotnet build/run + npm run dev (see AGENTS.md for full guide)
- **Database**: SQL Server (EF Core migrations)
- **Caching**: Redis (PassCache service)
- **Events**: Kafka (IEventPublisher/KafkaEventPublisher)
- **Auth**: JWT Bearer tokens
- **Monitoring**: Prometheus metrics at `/metrics`

## Tech Stack (One-Line Summary)
`.NET 7 API + YARP Gateway + React/TypeScript frontend (Vite) + SQL Server + Redis + Kafka`

## Quick Links
- **AGENTS.md**: Full dependency graph, build commands, troubleshooting
- **`.claude/memory/`**: Learned preferences, patterns, team rules
- **`.claude/skills/`**: Reusable code patterns, architecture guides
- **`.claude/agents/`**: Specialized task handlers (DevOps, Testing, Performance, etc.)

---

**Last Updated**: Post-build setup  
**Status**: ✅ Solution building and running locally  
**Next Milestone**: Configure appsettings.json and connect to external services

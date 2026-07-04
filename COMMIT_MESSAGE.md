#!/bin/bash
# commit-message.txt - PR commit template for fix/cs12-sql-server-setup

fix: Enable C# 12 primary constructors and configure local SQL Server connection

## Changes
- Add LangVersion 12.0 to AeroOps.Api.csproj and AeroOps.Gateway.csproj
- Fix ProducerConfig initialization with explicit type in Program.cs
- Update SQL Server connection string to use Windows Authentication (LAPTOP-NIJ2TH19)
- Reformat .csproj files for improved readability
- Create comprehensive AGENTS.md startup guide
- Add .claude/ context layer for faster onboarding

## Why
- Primary constructors (C# 12 feature) used in Controllers, Services, Data.cs
- Target-typed new() caused type inference ambiguity with ProducerBuilder
- Credentials should not be hardcoded in config files
- No operational documentation for full stack startup

## Testing
- ✅ Build: `dotnet build AeroOps.sln -c Debug` (passing)
- ✅ API: Running on http://localhost:52010 (health check verified)
- ✅ Gateway: Running on http://localhost:52011 (routing verified)
- ✅ Database: Connected to LAPTOP-NIJ2TH19 (EF Core verified)
- ✅ Frontend: http://localhost:3000 (ready)

## Impact
- Fixes build errors blocking development
- Improves security (no hardcoded credentials)
- Enables future feature development using C# 12 primary constructors
- Reduces onboarding time with comprehensive documentation

## Closes
- Fixes CS9058 compiler error (primary constructors)
- Fixes ProducerConfig type inference error
- Improves connection string security
- Adds operational documentation

---

To use this commit message:
1. Copy content to .git/COMMIT_EDITMSG
2. Run: git commit -F .git/COMMIT_EDITMSG
3. Push: git push origin fix/cs12-sql-server-setup

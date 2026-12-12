# StreamHub

StreamHub is a workshop project for applying **Networking + Testing** concepts using a real-time streaming platform.

## MVP Scope
- Live streaming + VOD
- WebRTC (browser) and RTMP (OBS) ingest support (design target)
- Real-time chat with replies and reactions (SignalR/WebSocket)
- Image/PDF uploads (max 10MB)
- ASP.NET Core backend + React frontend

## Repository Structure
- `docs/phases/` — project phases (discovery, requirements, design, etc.)
- `docs/system-design.md` — system design document
- `src/backend/` — ASP.NET Core solution (scaffold)
- `src/frontend/` — React app (scaffold)
- `docker-compose.yml` — local infrastructure (Postgres, Redis, MinIO, SRS)
- `.env.example` — environment variables template
- `jira-backlog.csv` — backlog draft for Jira import

## Documentation (Read in Order)
1. `docs/phases/01-discovery-business.md`
2. `docs/phases/02-requirements.md`
3. `docs/phases/03-estimation-capacity-planning.md`
4. `docs/phases/04-system-architecture.md`
5. `docs/phases/05-data-model-erd-storage.md`
6. `docs/phases/06-api-contracts-design.md`
7. `docs/phases/07-nfr-deep-dive.md`
8. `docs/phases/08-stack-and-db-selection.md`
9. `docs/phases/09-implementation-testing-delivery.md`

## Local Setup (Current Scaffold)
> Note: implementation is in progress; this is the initial scaffold.

### Prerequisites
- .NET SDK 8
- Node.js + npm
- Docker

### Start infrastructure
```bash
docker compose up -d
```

### Backend
```bash
dotnet build ./src/backend/StreamHub.sln
```

### Frontend
```bash
cd ./src/frontend
npm install
npm run dev
```

## Branching & PR Workflow (Suggested)
- `main` — stable branch
- `feature/<name>` — new work
- `docs/<name>` — documentation changes
- `fix/<name>` — bug fixes

Use Pull Requests for all changes (even solo) to keep history clean and reviewable.

## Status
- [x] Phase 1-3 docs drafted
- [x] Initial project scaffold created
- [ ] Backend API implementation (Auth/Streams/Chat/Uploads)
- [ ] Frontend feature integration
- [ ] Tests and load testing

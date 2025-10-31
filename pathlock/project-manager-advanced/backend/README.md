# Project Manager Advanced - Backend (.NET 8 + EF Core + JWT)

Web API with JWT auth, EF Core (SQLite by default, InMemory optional), projects and tasks, and a Smart Scheduler endpoint.

## Run

```bash
# From project-manager-advanced/backend
# SQLite (default)
dotnet run

# Or InMemory DB (no file persistence)
PM_DB=InMemory dotnet run
```

- API will listen on default Kestrel ports (e.g., `http://localhost:5000`).
- CORS allows requests from `http://localhost:5173` and optional `FRONTEND_URL`.

## Environment Variables
- `JWT_SECRET` (alias of `JWT__Key`)
- `JWT__Issuer` / `JWT__Audience`
- `ASPNETCORE_URLS` (e.g., `http://0.0.0.0:8080` in containers)
- `ConnectionStrings__Default` (e.g., `Data Source=/data/pm-advanced.db`)
- `PM_DB` = `InMemory` to force in-memory DB
- `FRONTEND_URL` — deployed frontend URL for CORS

## Deploy to Render.com (Docker)
1. Push this repo to GitHub.
2. Create a Render Web Service.
3. Connect repo and select the `project-manager-advanced/backend` folder.
4. Render will use the `Dockerfile`. Set env vars:
   - `ASPNETCORE_URLS = http://0.0.0.0:8080`
   - `JWT_SECRET = <your-secret>`
   - `ConnectionStrings__Default = Data Source=pm-advanced.db`
   - `FRONTEND_URL = https://your-advanced-frontend.vercel.app`
5. Deploy and note the live API URL (e.g., `https://your-advanced-api.onrender.com`).

## Endpoints
- Auth: `POST /api/auth/register`, `POST /api/auth/login`
- Projects: CRUD at `/api/projects`
- Tasks: CRUD + toggle at `/api/projects/{projectId}/tasks`
- Scheduler: `POST /api/v1/projects/{projectId}/schedule`

## Data Model
- User 1→N Project
- Project 1→N Task

SQLite database file: `pm-advanced.db` (or path via `ConnectionStrings__Default`).

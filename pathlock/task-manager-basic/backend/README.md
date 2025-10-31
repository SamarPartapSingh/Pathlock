# Task Manager Basic - Backend (.NET 8)

Minimal REST API built with .NET 8 using in-memory storage and CORS for the frontend.

## Run

```bash
 dotnet run
```

- The API listens on the default Kestrel ports (typically `http://localhost:5000`).
- CORS is enabled for `http://localhost:5173` and optional `FRONTEND_URL`.

## Environment Variables
- `JWT_SECRET` (optional; alias to `JWT__Key`)
- `ASPNETCORE_URLS` (e.g., `http://0.0.0.0:8080` in containers)
- `ConnectionStrings__Default` (not used for in-memory storage but reserved for consistency)
- `FRONTEND_URL` (your deployed frontend URL for CORS)

## Endpoints

- `GET /api/tasks` — list all tasks
- `POST /api/tasks` — create a task
  - body: `{ "description": string }`
- `PUT /api/tasks/{id}` — update a task
  - body: `{ "description"?: string, "isCompleted"?: boolean }`
- `DELETE /api/tasks/{id}` — delete a task

## Deploy to Render.com (Docker)
1. Push this repo to GitHub.
2. Create Render Web Service.
3. Connect repo and select the `task-manager-basic/backend` folder.
4. Render will use `Dockerfile`. Ensure env vars are set:
   - `ASPNETCORE_URLS = http://0.0.0.0:8080`
   - `FRONTEND_URL = https://your-frontend.vercel.app`
   - `JWT_SECRET = <your-secret>`
   - `ConnectionStrings__Default` (optional)
5. Deploy and note the live API URL (e.g., `https://your-basic-api.onrender.com`).

## Notes
- Data is stored in-memory only and resets on app restart.

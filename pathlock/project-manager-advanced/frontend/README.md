# Project Manager Advanced - Frontend (React + TS + Tailwind + Router)

Pages:
- Login / Register
- Dashboard (projects)
- Project Details (tasks + Smart Scheduler)

## Run

```bash
npm install
npm start
```

- Dev server at `http://localhost:5173`.
- API base URL configured via `VITE_API_BASE` (defaults to `http://localhost:5000`).

## Environment
- `VITE_API_BASE` — your deployed backend base URL (e.g., `https://your-advanced-api.onrender.com`).

## Deploy to Vercel
1. Push this frontend to GitHub.
2. Create a new Vercel project.
3. Link the repository and set Root Directory to `project-manager-advanced/frontend`.
4. Build command: `npm run build`. Output: `dist`. Framework preset: `create-react-app`.
5. Set Environment Variable: `VITE_API_BASE = https://your-advanced-api.onrender.com`.
6. Deploy and verify the live site connects to the backend.

## Features
- JWT stored in `localStorage` and attached via Axios interceptor
- CRUD projects and tasks; toggle completion
- Generate schedule via `POST /api/v1/projects/{projectId}/schedule`
- Basic Gantt-style timeline layout using Tailwind

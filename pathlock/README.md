# PLC Home Coding Assignment Oct 2025

This repo contains two apps:

- `task-manager-basic/`
  - Backend: .NET 8 minimal API (in-memory)
  - Frontend: React + TypeScript + Tailwind
- `project-manager-advanced/`
  - Backend: .NET 8 + EF Core + JWT + Smart Scheduler
  - Frontend: React + TypeScript + Tailwind + React Router

## Tech Stack
- .NET 8, EF Core, JWT
- React 18 + TypeScript, Vite, TailwindCSS
- Axios, React Router

## Local Development
- Task Manager Basic
  - Backend: `cd task-manager-basic/backend && dotnet run`
  - Frontend: `cd task-manager-basic/frontend && npm install && npm start`
- Project Manager Advanced
  - Backend: `cd project-manager-advanced/backend && dotnet run`
  - Frontend: `cd project-manager-advanced/frontend && npm install && npm start`

## Deployment Links (replace after deploy)
- Basic Backend (Render): https://<pending>
- Basic Frontend (Vercel): https://<pending>
- Advanced Backend (Render): https://<pending>
- Advanced Frontend (Vercel): https://<pending>

## Notes
- Configure frontends with `VITE_API_BASE` to point to the respective backend URL.
- Backends support `FRONTEND_URL` for CORS.
- Advanced backend supports SQLite by default and InMemory via `PM_DB=InMemory`.

## Credits & Estimated Time
- Author: Your Name
- Time Spent: ~X hours (update per PDF)

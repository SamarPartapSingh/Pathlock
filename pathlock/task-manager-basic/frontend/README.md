# Task Manager Basic - Frontend (React + TypeScript + Tailwind)

SPA that manages a list of tasks, calling the .NET backend. Uses Axios, React hooks, Tailwind CSS, and localStorage.

## Run

```bash
 npm install
 npm start
```

- Dev server: `http://localhost:5173`
- Backend base URL is configured via `VITE_API_BASE` (defaults to `http://localhost:5000`).

## Environment
- `VITE_API_BASE` — your backend base URL (e.g., `https://your-basic-api.onrender.com`)

## Deploy to Vercel
1. Push this frontend to GitHub.
2. Create a new Vercel project.
3. Link the repository and set Root Directory to `task-manager-basic/frontend`.
4. Build command: `npm run build`. Output: `dist`. Framework preset: `create-react-app`.
5. Add Environment Variable: `VITE_API_BASE = https://your-basic-api.onrender.com`.
6. Deploy and test the live site.

## Stack
- React + TypeScript (Vite)
- Tailwind CSS (see `src/index.css` and `tailwind.config.ts`)
- Axios for API requests (see `src/api.ts`)
- Local persistence via `localStorage`

## Scripts
- `npm start` — start Vite dev server
- `npm run build` — type-check and build
- `npm run preview` — preview production build

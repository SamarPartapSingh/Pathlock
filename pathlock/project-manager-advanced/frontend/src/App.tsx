import React from 'react'
import { Link, Outlet, RouteObject, createBrowserRouter } from 'react-router-dom'
import { RouterProvider } from 'react-router'
import { AuthProvider, useAuth } from './auth'
import { Dashboard } from './pages/Dashboard'
import { Login } from './pages/Login'
import { Register } from './pages/Register'
import { ProjectDetails } from './pages/ProjectDetails'

function Layout() {
  const { auth, logout } = useAuth()
  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <header className="bg-white border-b border-slate-200">
        <div className="max-w-5xl mx-auto p-4 flex items-center justify-between">
          <Link to="/" className="font-semibold">PM Advanced</Link>
          <div className="text-sm">
            {auth.token ? (
              <div className="flex items-center gap-3">
                <span>Hi, {auth.username}</span>
                <button onClick={logout} className="rounded bg-slate-100 px-3 py-1 hover:bg-slate-200">Logout</button>
              </div>
            ) : (
              <div className="flex items-center gap-4">
                <Link to="/login" className="text-blue-600">Login</Link>
                <Link to="/register" className="text-blue-600">Register</Link>
              </div>
            )}
          </div>
        </div>
      </header>
      <main className="max-w-5xl mx-auto p-4">
        <Outlet />
      </main>
    </div>
  )
}

function RequireAuth({ children }: { children: React.ReactNode }) {
  const { auth } = useAuth()
  if (!auth.token) {
    return (
      <div className="p-6 rounded border border-amber-300 bg-amber-50">
        Please login to continue.
      </div>
    )
  }
  return <>{children}</>
}

const routes: RouteObject[] = [
  {
    path: '/',
    element: <Layout />,
    children: [
      { index: true, element: <RequireAuth><Dashboard /></RequireAuth> },
      { path: 'login', element: <Login /> },
      { path: 'register', element: <Register /> },
      { path: 'projects/:projectId', element: <RequireAuth><ProjectDetails /></RequireAuth> },
    ],
  },
]

const router = createBrowserRouter(routes)

export function App() {
  return (
    <AuthProvider>
      <RouterProvider router={router} />
    </AuthProvider>
  )
}

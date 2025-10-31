import React, { createContext, useContext, useEffect, useMemo, useState } from 'react'
import { login as apiLogin, register as apiRegister, AuthResponse } from './api'

export type AuthState = {
  userId: number | null
  username: string | null
  token: string | null
}

const AuthCtx = createContext<{
  auth: AuthState
  setAuth: React.Dispatch<React.SetStateAction<AuthState>>
  doLogin: (u: string, p: string) => Promise<void>
  doRegister: (u: string, p: string) => Promise<void>
  logout: () => void
} | null>(null)

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [auth, setAuth] = useState<AuthState>(() => {
    const token = localStorage.getItem('pm.token')
    const username = localStorage.getItem('pm.username')
    const userId = localStorage.getItem('pm.userId')
    return { token, username, userId: userId ? parseInt(userId) : null }
  })

  useEffect(() => {
    if (auth.token) localStorage.setItem('pm.token', auth.token)
    else localStorage.removeItem('pm.token')
    if (auth.username) localStorage.setItem('pm.username', auth.username)
    else localStorage.removeItem('pm.username')
    if (auth.userId != null) localStorage.setItem('pm.userId', String(auth.userId))
    else localStorage.removeItem('pm.userId')
  }, [auth])

  async function doLogin(username: string, password: string) {
    const res = await apiLogin(username, password)
    setFromAuthResponse(res)
  }
  async function doRegister(username: string, password: string) {
    const res = await apiRegister(username, password)
    setFromAuthResponse(res)
  }
  function setFromAuthResponse(res: AuthResponse) {
    setAuth({ token: res.token, username: res.username, userId: res.userId })
  }
  function logout() {
    setAuth({ token: null, username: null, userId: null })
  }

  const value = useMemo(() => ({ auth, setAuth, doLogin, doRegister, logout }), [auth])
  return <AuthCtx.Provider value={value}>{children}</AuthCtx.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthCtx)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}

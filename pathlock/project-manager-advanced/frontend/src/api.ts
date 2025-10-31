import axios from 'axios'

export const API_BASE = (import.meta as any).env?.VITE_API_BASE || import.meta.env.VITE_API_BASE || 'http://localhost:5000'

export const api = axios.create({ baseURL: API_BASE })

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('pm.token')
  if (token) {
    config.headers = config.headers ?? {}
    config.headers['Authorization'] = `Bearer ${token}`
  }
  return config
})

export type AuthResponse = { userId: number; username: string; token: string }
export async function register(username: string, password: string) {
  const res = await api.post<AuthResponse>('/api/auth/register', { username, password })
  return res.data
}
export async function login(username: string, password: string) {
  const res = await api.post<AuthResponse>('/api/auth/login', { username, password })
  return res.data
}

export type Project = { id: number; name: string; description?: string | null }
export async function listProjects() {
  const res = await api.get<Project[]>('/api/projects')
  return res.data
}
export async function createProject(name: string, description?: string | null) {
  const res = await api.post<Project>('/api/projects', { name, description })
  return res.data
}
export async function getProject(projectId: number) {
  const res = await api.get<{ project: Project; tasks: TaskItem[] }>(`/api/projects/${projectId}`)
  return res.data
}
export async function updateProject(projectId: number, payload: Partial<Project>) {
  const res = await api.put<Project>(`/api/projects/${projectId}`, payload)
  return res.data
}
export async function deleteProject(projectId: number) {
  await api.delete(`/api/projects/${projectId}`)
}

export type TaskItem = {
  id: number
  title: string
  notes?: string | null
  isCompleted: boolean
  estimatedHours?: number | null
  dueDate?: string | null
}
export async function listTasks(projectId: number) {
  const res = await api.get<TaskItem[]>(`/api/projects/${projectId}/tasks`)
  return res.data
}
export async function createTask(projectId: number, payload: { title: string; notes?: string | null; estimatedHours?: number | null; dueDate?: string | null }) {
  const res = await api.post<TaskItem>(`/api/projects/${projectId}/tasks`, payload)
  return res.data
}
export async function updateTask(projectId: number, taskId: number, payload: Partial<TaskItem>) {
  const res = await api.put<TaskItem>(`/api/projects/${projectId}/tasks/${taskId}`, payload)
  return res.data
}
export async function deleteTask(projectId: number, taskId: number) {
  await api.delete(`/api/projects/${projectId}/tasks/${taskId}`)
}
export async function toggleTask(projectId: number, taskId: number) {
  const res = await api.post<TaskItem>(`/api/projects/${projectId}/tasks/${taskId}/toggle`)
  return res.data
}

export type ScheduleItem = { taskId: number; start: string; end: string }
export type ScheduleResponse = { projectId: number; schedule: ScheduleItem[] }
export async function generateSchedule(projectId: number, payload: { workHoursPerDay?: number; priorityOrder?: string }) {
  const res = await api.post<ScheduleResponse>(`/api/v1/projects/${projectId}/schedule`, payload)
  return res.data
}

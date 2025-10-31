import axios from 'axios'

const base = (import.meta as any).env?.VITE_API_BASE || import.meta.env.VITE_API_BASE || 'http://localhost:5000'

const api = axios.create({
  baseURL: base,
})

export type TaskItem = {
  id: number
  description: string
  isCompleted: boolean
}

export async function fetchTasks(): Promise<TaskItem[]> {
  const res = await api.get<TaskItem[]>('/api/tasks')
  return res.data
}

export async function createTask(description: string): Promise<TaskItem> {
  const res = await api.post<TaskItem>('/api/tasks', { description })
  return res.data
}

export async function updateTask(id: number, payload: Partial<Omit<TaskItem, 'id'>>): Promise<TaskItem> {
  const res = await api.put<TaskItem>(`/api/tasks/${id}`, payload)
  return res.data
}

export async function deleteTask(id: number): Promise<void> {
  await api.delete(`/api/tasks/${id}`)
}

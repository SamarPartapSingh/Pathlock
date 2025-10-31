import React, { useEffect, useMemo, useState } from 'react'
import { TaskItem, fetchTasks, createTask, updateTask, deleteTask } from './api'

const STORAGE_KEY = 'tm-basic.tasks'

export function App() {
  const [tasks, setTasks] = useState<TaskItem[]>([])
  const [newDescription, setNewDescription] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)

  // Load from localStorage first for instant UI
  useEffect(() => {
    const cached = localStorage.getItem(STORAGE_KEY)
    if (cached) {
      try {
        const parsed: TaskItem[] = JSON.parse(cached)
        setTasks(parsed)
      } catch {}
    }
  }, [])

  // Persist to localStorage
  useEffect(() => {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(tasks))
  }, [tasks])

  // Fetch from backend to sync
  useEffect(() => {
    setLoading(true)
    setError(null)
    fetchTasks()
      .then(setTasks)
      .catch(() => setError('Failed to fetch tasks from API'))
      .finally(() => setLoading(false))
  }, [])

  const remaining = useMemo(() => tasks.filter(t => !t.isCompleted).length, [tasks])

  async function handleAdd() {
    const desc = newDescription.trim()
    if (!desc) return
    setLoading(true)
    setError(null)
    try {
      const created = await createTask(desc)
      setTasks(prev => [...prev, created])
      setNewDescription('')
    } catch {
      setError('Failed to add task')
    } finally {
      setLoading(false)
    }
  }

  async function handleToggle(task: TaskItem) {
    setLoading(true)
    setError(null)
    try {
      const updated = await updateTask(task.id, { isCompleted: !task.isCompleted })
      setTasks(prev => prev.map(t => (t.id === updated.id ? updated : t)))
    } catch {
      setError('Failed to update task')
    } finally {
      setLoading(false)
    }
  }

  async function handleDelete(id: number) {
    setLoading(true)
    setError(null)
    try {
      await deleteTask(id)
      setTasks(prev => prev.filter(t => t.id !== id))
    } catch {
      setError('Failed to delete task')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="min-h-screen bg-slate-50 text-slate-900">
      <div className="max-w-xl mx-auto p-6">
        <h1 className="text-2xl font-bold">Task Manager (Basic)</h1>
        <p className="text-sm text-slate-600 mt-1">Simple CRUD with local in-memory backend.</p>

        <div className="mt-6 flex gap-2">
          <input
            className="flex-1 rounded border border-slate-300 px-3 py-2 focus:outline-none focus:ring-2 focus:ring-blue-500"
            placeholder="Add a new task"
            value={newDescription}
            onChange={e => setNewDescription(e.target.value)}
            onKeyDown={e => { if (e.key === 'Enter') handleAdd() }}
          />
          <button
            onClick={handleAdd}
            className="rounded bg-blue-600 px-4 py-2 text-white hover:bg-blue-700 disabled:opacity-50"
            disabled={!newDescription.trim() || loading}
          >Add</button>
        </div>

        {error && (
          <div className="mt-4 rounded border border-red-300 bg-red-50 p-3 text-sm text-red-700">{error}</div>
        )}

        <div className="mt-4 text-sm text-slate-600">
          {loading ? 'Loading…' : `${remaining} remaining / ${tasks.length} total`}
        </div>

        <ul className="mt-4 space-y-2">
          {tasks.map(task => (
            <li key={task.id} className="flex items-center justify-between rounded border border-slate-200 bg-white p-3">
              <div className="flex items-center gap-3">
                <input
                  type="checkbox"
                  checked={task.isCompleted}
                  onChange={() => handleToggle(task)}
                  className="h-4 w-4 accent-blue-600"
                />
                <span className={task.isCompleted ? 'line-through text-slate-400' : ''}>{task.description}</span>
              </div>
              <button
                onClick={() => handleDelete(task.id)}
                className="rounded bg-slate-100 px-3 py-1 text-slate-700 hover:bg-slate-200"
              >Delete</button>
            </li>
          ))}
        </ul>
      </div>
    </div>
  )
}

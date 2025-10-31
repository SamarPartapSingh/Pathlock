import React, { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { Project, createProject, deleteProject, listProjects } from '../api'

export function Dashboard() {
  const [projects, setProjects] = useState<Project[]>([])
  const [name, setName] = useState('')
  const [description, setDescription] = useState('')
  const [loading, setLoading] = useState(false)

  async function load() {
    setLoading(true)
    try {
      const data = await listProjects()
      setProjects(data)
    } finally {
      setLoading(false)
    }
  }

  useEffect(() => { load() }, [])

  async function add() {
    if (!name.trim()) return
    setLoading(true)
    try {
      const p = await createProject(name.trim(), description || undefined)
      setProjects(prev => [...prev, p])
      setName('')
      setDescription('')
    } finally { setLoading(false) }
  }

  async function remove(id: number) {
    setLoading(true)
    try {
      await deleteProject(id)
      setProjects(prev => prev.filter(p => p.id !== id))
    } finally { setLoading(false) }
  }

  return (
    <div>
      <h1 className="text-xl font-semibold">Your Projects</h1>

      <div className="mt-4 flex gap-2">
        <input className="border rounded px-3 py-2 flex-1" placeholder="Project name" value={name} onChange={e => setName(e.target.value)} />
        <input className="border rounded px-3 py-2 flex-1" placeholder="Description (optional)" value={description} onChange={e => setDescription(e.target.value)} />
        <button onClick={add} disabled={!name.trim() || loading} className="rounded bg-blue-600 text-white px-4 py-2">Add</button>
      </div>

      <ul className="mt-6 space-y-2">
        {projects.map(p => (
          <li key={p.id} className="flex items-center justify-between border rounded bg-white p-3">
            <div>
              <Link className="text-blue-600 font-medium" to={`/projects/${p.id}`}>{p.name}</Link>
              {p.description && <div className="text-sm text-slate-600">{p.description}</div>}
            </div>
            <button onClick={() => remove(p.id)} className="rounded bg-slate-100 px-3 py-1 hover:bg-slate-200">Delete</button>
          </li>
        ))}
      </ul>

      {loading && <div className="mt-4 text-sm text-slate-600">Loading…</div>}
    </div>
  )
}

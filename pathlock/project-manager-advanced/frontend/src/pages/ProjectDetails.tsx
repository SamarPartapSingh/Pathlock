import React, { useEffect, useMemo, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { ScheduleResponse, TaskItem, createTask, deleteTask, generateSchedule, getProject, toggleTask, updateTask } from '../api'

export function ProjectDetails() {
  const { projectId } = useParams()
  const pid = Number(projectId)
  const [title, setTitle] = useState('')
  const [notes, setNotes] = useState('')
  const [estimatedHours, setEstimatedHours] = useState<number | ''>('')
  const [dueDate, setDueDate] = useState('')

  const [projectName, setProjectName] = useState('')
  const [tasks, setTasks] = useState<TaskItem[]>([])
  const [loading, setLoading] = useState(false)
  const [schedule, setSchedule] = useState<ScheduleResponse | null>(null)
  const [success, setSuccess] = useState<string | null>(null)

  async function load() {
    setLoading(true)
    try {
      const data = await getProject(pid)
      setProjectName(data.project.name)
      setTasks(data.tasks)
    } finally {
      setLoading(false)
    }
  }
  useEffect(() => { if (pid) load() }, [pid])

  async function addTask() {
    if (!title.trim()) return
    setLoading(true)
    try {
      const t = await createTask(pid, { title: title.trim(), notes: notes || undefined, estimatedHours: estimatedHours === '' ? undefined : Number(estimatedHours), dueDate: dueDate || undefined })
      setTasks(prev => [...prev, t])
      setTitle('')
      setNotes('')
      setEstimatedHours('')
      setDueDate('')
    } finally { setLoading(false) }
  }

  async function toggle(t: TaskItem) {
    setLoading(true)
    try {
      const updated = await toggleTask(pid, t.id)
      setTasks(prev => prev.map(x => x.id === updated.id ? updated : x))
    } finally { setLoading(false) }
  }

  async function remove(id: number) {
    setLoading(true)
    try {
      await deleteTask(pid, id)
      setTasks(prev => prev.filter(x => x.id !== id))
    } finally { setLoading(false) }
  }

  async function scheduleNow() {
    setLoading(true)
    setSuccess(null)
    try {
      const result = await generateSchedule(pid, { workHoursPerDay: 6, priorityOrder: 'due' })
      setSchedule(result)
      setSuccess('Schedule generated successfully')
      setTimeout(() => setSuccess(null), 3000)
    } finally { setLoading(false) }
  }

  const minDate = useMemo(() => schedule?.schedule.reduce((min, s) => min && min < s.start ? min : s.start, undefined as string | undefined), [schedule])

  return (
    <div>
      <div className="flex flex-col sm:flex-row sm:items-center gap-3">
        <Link to="/" className="text-blue-600">← Back</Link>
        <h1 className="text-xl font-semibold">{projectName || 'Project'}</h1>
      </div>

      <div className="mt-4 grid grid-cols-1 md:grid-cols-2 gap-4">
        <div>
          <h2 className="font-medium">Tasks</h2>
          <div className="mt-2 flex flex-col gap-2">
            <input className="border rounded px-3 py-2" placeholder="Title" value={title} onChange={e => setTitle(e.target.value)} />
            <input className="border rounded px-3 py-2" placeholder="Notes (optional)" value={notes} onChange={e => setNotes(e.target.value)} />
            <div className="flex flex-col sm:flex-row gap-2">
              <input className="border rounded px-3 py-2 sm:w-40" placeholder="Estimated hours" value={estimatedHours} onChange={e => setEstimatedHours(e.target.value === '' ? '' : Number(e.target.value))} />
              <input className="border rounded px-3 py-2" type="date" value={dueDate} onChange={e => setDueDate(e.target.value)} />
              <button onClick={addTask} className="rounded bg-blue-600 text-white px-4 py-2">Add</button>
            </div>
          </div>

          <ul className="mt-4 space-y-2">
            {tasks.map(t => (
              <li key={t.id} className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2 border rounded bg-white p-3">
                <div className="flex items-center gap-3">
                  <input type="checkbox" checked={t.isCompleted} onChange={() => toggle(t)} className="h-4 w-4" />
                  <div>
                    <div className={t.isCompleted ? 'line-through text-slate-400' : ''}>{t.title}</div>
                    <div className="text-xs text-slate-500">{t.estimatedHours ?? 0}h {t.dueDate ? `• due ${t.dueDate}` : ''}</div>
                  </div>
                </div>
                <button onClick={() => remove(t.id)} className="rounded bg-slate-100 px-3 py-1 hover:bg-slate-200">Delete</button>
              </li>
            ))}
          </ul>
        </div>

        <div>
          <div className="flex flex-col sm:flex-row sm:items-center sm:justify-between gap-2">
            <h2 className="font-medium">Smart Scheduler</h2>
            <button onClick={scheduleNow} className="rounded bg-emerald-600 text-white px-4 py-2">Generate Schedule</button>
          </div>
          <div className="mt-3 text-sm text-slate-600">Automatically distribute tasks sequentially by available hours/day.</div>

          {success && <div className="mt-3 rounded border border-emerald-300 bg-emerald-50 p-2 text-emerald-700 text-sm">{success}</div>}

          <div className="mt-4 border rounded bg-white p-3 overflow-x-auto">
            {!schedule && <div className="text-sm text-slate-600">No schedule yet.</div>}
            {schedule && (
              <div className="space-y-2 min-w-[320px]">
                {schedule.schedule.map(item => (
                  <TimelineRow key={item.taskId} item={item} minDate={minDate} />
                ))}
              </div>
            )}
          </div>
        </div>
      </div>

      {loading && <div className="mt-4 text-sm text-slate-600">Loading…</div>}
    </div>
  )
}

function daysBetween(a: string, b: string) {
  const d1 = new Date(a).getTime()
  const d2 = new Date(b).getTime()
  return Math.round((d2 - d1) / (1000 * 60 * 60 * 24))
}

function TimelineRow({ item, minDate }: { item: { taskId: number; start: string; end: string }, minDate?: string }) {
  const start = item.start
  const end = item.end
  const offset = minDate ? daysBetween(minDate, start) : 0
  const length = daysBetween(start, end) + 1
  return (
    <div className="flex items-center gap-2">
      <div className="w-24 text-xs text-slate-600">Task #{item.taskId}</div>
      <div className="flex-1">
        <div className="h-6 bg-slate-100 relative">
          <div className="absolute top-0 h-6 bg-emerald-400" style={{ left: `${offset * 24}px`, width: `${length * 24}px` }} />
        </div>
        <div className="text-[10px] text-slate-500">{start} → {end}</div>
      </div>
    </div>
  )
}

import { useState, useEffect } from 'react'
import { DoorAuditLog, accessMonitoringService } from '../services/accessMonitoringService'

export const useDoorAuditLog = (doorId: string, pageNumber: number = 1, pageSize: number = 50) => {
  const [logs, setLogs] = useState<DoorAuditLog[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const fetchLogs = async () => {
      try {
        setLoading(true)
        const data = await accessMonitoringService.getDoorAuditLog(doorId, pageNumber, pageSize)
        setLogs(data)
        setError(null)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to fetch audit log')
      } finally {
        setLoading(false)
      }
    }

    fetchLogs()
  }, [doorId, pageNumber, pageSize])

  return { logs, loading, error }
}
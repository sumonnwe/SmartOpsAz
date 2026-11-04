import { useState, useEffect } from 'react'
import { TemperatureReading, environmentService } from '../services/environmentService'

export const useTemperatureData = (zoneId?: string) => {
  const [data, setData] = useState<TemperatureReading[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const fetchData = async () => {
      try {
        setLoading(true)
        const readings = zoneId
          ? [await environmentService.getTemperatureByZone(zoneId)]
          : await environmentService.getTemperatureReadings()
        setData(readings.filter((r): r is TemperatureReading => r !== null))
        setError(null)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to fetch temperature data')
      } finally {
        setLoading(false)
      }
    }

    fetchData()
    const interval = setInterval(fetchData, 30000)

    return () => clearInterval(interval)
  }, [zoneId])

  return { data, loading, error }
}
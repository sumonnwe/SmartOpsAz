import apiClient from './api-client'

export interface TemperatureReading {
  zoneId: string
  currentTemperature: number
  minThreshold: number
  maxThreshold: number
  timestamp: string
}

export interface ExcursionHistory {
  id: string
  zoneId: string
  temperature: number
  minThreshold: number
  maxThreshold: number
  occurredAt: string
  durationSeconds: number
}

export const environmentService = {
  async getTemperatureReadings(): Promise<TemperatureReading[]> {
    const response = await apiClient.get<TemperatureReading[]>('/api/v1/environment/current-readings')
    return response.data
  },

  async getTemperatureByZone(zoneId: string): Promise<TemperatureReading | null> {
    const response = await apiClient.get<TemperatureReading>(`/api/v1/environment/zones/${zoneId}/current`)
    return response.data
  },

  async getExcursionHistory(
    zoneId: string,
    from?: string,
    to?: string
  ): Promise<ExcursionHistory[]> {
    const params = new URLSearchParams()
    if (from) params.append('from', from)
    if (to) params.append('to', to)

    const response = await apiClient.get<ExcursionHistory[]>(
      `/api/v1/excursion-analytics/zones/${zoneId}/history`,
      { params }
    )
    return response.data
  }
}
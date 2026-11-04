import apiClient from './api-client'

export interface DashboardSummary {
    totalDevices: number
    onlineDevices: number
    offlineDevices: number
    activeAlerts: number
    maintenanceOverdue: number
    widgets: Widget[]
}

export interface Widget {
    id: string
    title: string
    type: string
    data: Record<string, unknown>
}

export const dashboardService = {
    async getDashboardSummary(): Promise<DashboardSummary> {
        const response = await apiClient.get<DashboardSummary>('/api/v1/dashboard/summary')
        return response.data
    }
}
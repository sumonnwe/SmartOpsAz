import apiClient from './api-client'

export interface DoorStatus {
  id: string
  name: string
  status: 'locked' | 'unlocked'
  lastStatusChangeAt: string
  lastAccessBy?: string
}

export interface DoorAuditLog {
  id: string
  doorId: string
  accessBy: string
  action: 'opened' | 'closed' | 'locked' | 'unlocked'
  accessAt: string
}

export const accessMonitoringService = {
  async getDoorStatus(doorId: string): Promise<DoorStatus> {
    const response = await apiClient.get<DoorStatus>(`/api/v1/doors/${doorId}/status`)
    return response.data
  },

  async getAllDoorStatuses(): Promise<DoorStatus[]> {
    const response = await apiClient.get<DoorStatus[]>('/api/v1/doors')
    return response.data
  },

  async getDoorAuditLog(
    doorId: string,
    pageNumber: number = 1,
    pageSize: number = 50
  ): Promise<DoorAuditLog[]> {
    const response = await apiClient.get<DoorAuditLog[]>(
      `/api/v1/doors/${doorId}/audit-log`,
      { params: { pageNumber, pageSize } }
    )
    return response.data
  }
}
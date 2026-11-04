import apiClient from './api-client'

export interface Alert {
  id: string
  resourceId: string
  severity: 'critical' | 'warning' | 'info'
  title: string
  message: string
  status: 'open' | 'acknowledged' | 'resolved'
  createdAt: string
}

export interface AlertRule {
  id: string
  name: string
  description: string
  eventType: string
  severity: string
  isEnabled: boolean
}

export interface CreateAlertRuleRequest {
  name: string
  description: string
  eventType: string
  condition: string
  severity: string
  notificationChannels: string[]
}

export const alertService = {
  async getAlerts(): Promise<Alert[]> {
    const response = await apiClient.get<Alert[]>('/api/v1/alerts')
    return response.data
  },

  async getAlertById(id: string): Promise<Alert> {
    const response = await apiClient.get<Alert>(`/api/v1/alerts/${id}`)
    return response.data
  },

  async acknowledgeAlert(id: string): Promise<void> {
    await apiClient.post(`/api/v1/alerts/${id}/acknowledge`)
  },

  async resolveAlert(id: string): Promise<void> {
    await apiClient.post(`/api/v1/alerts/${id}/resolve`)
  },

  async getAllRules(): Promise<AlertRule[]> {
    const response = await apiClient.get<AlertRule[]>('/api/v1/alert-rules')
    return response.data
  },

  async getRuleById(id: string): Promise<AlertRule> {
    const response = await apiClient.get<AlertRule>(`/api/v1/alert-rules/${id}`)
    return response.data
  },

  async createRule(rule: CreateAlertRuleRequest): Promise<AlertRule> {
    const response = await apiClient.post<AlertRule>('/api/v1/alert-rules', rule)
    return response.data
  },

  async updateRule(id: string, rule: CreateAlertRuleRequest): Promise<AlertRule> {
    const response = await apiClient.put<AlertRule>(`/api/v1/alert-rules/${id}`, rule)
    return response.data
  },

  async deleteRule(id: string): Promise<void> {
    await apiClient.delete(`/api/v1/alert-rules/${id}`)
  }
}
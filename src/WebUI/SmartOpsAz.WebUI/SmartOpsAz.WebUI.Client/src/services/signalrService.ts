import * as signalR from '@microsoft/signalr'

export interface AlertRealTimeEvent {
  alertId: string
  title: string
  severity: 'critical' | 'warning' | 'info'
  createdAtUtc: string
  sourceEventId?: string
  sourceService?: string
}

export interface AlertAcknowledgedEvent {
  alertId: string
  acknowledgedByUserId: string
  acknowledgedAtUtc: string
}

export interface AlertResolvedEvent {
  alertId: string
  resolvedByUserId: string
  resolutionNotes?: string
  resolvedAtUtc: string
}

export interface AlertEscalatedEvent {
  alertId: string
  escalationLevel: number
  escalationReason: string
  severity: 'critical' | 'warning' | 'info'
  escalatedAtUtc: string
}

export interface SignalRConnection {
  connect: () => Promise<void>
  disconnect: () => Promise<void>
  onDeviceStatusChanged: (callback: (deviceId: string, status: string) => void) => void
  onAlertCreated: (callback: (alert: AlertRealTimeEvent) => void) => void
  onAlertAcknowledged: (callback: (event: AlertAcknowledgedEvent) => void) => void
  onAlertResolved: (callback: (event: AlertResolvedEvent) => void) => void
  onAlertEscalated: (callback: (event: AlertEscalatedEvent) => void) => void
  onTemperatureUpdate: (callback: (zoneId: string, temperature: number) => void) => void
  onDoorStatusChanged: (callback: (doorId: string, status: string) => void) => void
}

let connection: signalR.HubConnection | null = null

export const signalrService: SignalRConnection = {
  async connect() {
    if (connection?.state === signalR.HubConnectionState.Connected) {
      return
    }

    const token = localStorage.getItem('access_token')
    connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/dashboard', {
        accessTokenFactory: () => token || ''
      })
      .withAutomaticReconnect()
      .withHubProtocol(new signalR.JsonHubProtocol())
      .configureLogging(signalR.LogLevel.Information)
      .build()

    await connection.start()
  },

  async disconnect() {
    if (connection) {
      await connection.stop()
    }
  },

  onDeviceStatusChanged(callback) {
    if (connection) {
      connection.on('DeviceStatusChanged', callback)
    }
  },

  onAlertCreated(callback) {
    if (connection) {
      connection.on('AlertRaised', callback)
    }
  },

  onAlertAcknowledged(callback) {
    if (connection) {
      connection.on('AlertAcknowledged', callback)
    }
  },

  onAlertResolved(callback) {
    if (connection) {
      connection.on('AlertResolved', callback)
    }
  },

  onAlertEscalated(callback) {
    if (connection) {
      connection.on('AlertEscalated', callback)
    }
  },

  onTemperatureUpdate(callback) {
    if (connection) {
      connection.on('TemperatureUpdate', callback)
    }
  },

  onDoorStatusChanged(callback) {
    if (connection) {
      connection.on('DoorStatusChanged', callback)
    }
  }
}
import * as signalR from '@microsoft/signalr'

export interface SignalRConnection {
  connect: () => Promise<void>
  disconnect: () => Promise<void>
  onDeviceStatusChanged: (callback: (deviceId: string, status: string) => void) => void
  onAlertCreated: (callback: (alert: Record<string, unknown>) => void) => void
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
      connection.on('AlertCreated', callback)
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
/* eslint-disable @typescript-eslint/no-unused-vars */
import React, { createContext, useContext } from 'react'
import { useSignalR } from '../../../hooks/useSignalR'
import { signalrService } from '../../../services/signalrService'

interface DashboardHubContextType {
  isConnected: boolean
  signalrService: typeof signalrService
}

const DashboardHubContext = createContext<DashboardHubContextType | null>(null)

export const DashboardHubProvider: React.FC<{ children: React.ReactNode }> = ({ children }) => {
  useSignalR()

  // Determine connection status
  const [isConnected, setIsConnected] = React.useState(false)

  React.useEffect(() => {
    // Check connection status periodically
    const checkConnection = async () => {
      try {
        await signalrService.connect()
        setIsConnected(true)
      } catch (err) {
        console.warn('SignalR connection not available:', err)
        setIsConnected(false)
      }
    }

    checkConnection()
  }, [])

  return (
    <DashboardHubContext.Provider value={{ isConnected, signalrService }}>
      {children}
    </DashboardHubContext.Provider>
  )
}

export const useDashboardHub = () => {
  const context = useContext(DashboardHubContext)
  if (!context) {
    throw new Error('useDashboardHub must be used within DashboardHubProvider')
  }
  return context
}

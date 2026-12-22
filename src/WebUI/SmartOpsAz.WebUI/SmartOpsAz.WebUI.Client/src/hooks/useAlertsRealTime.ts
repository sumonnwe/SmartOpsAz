/* eslint-disable @typescript-eslint/no-unused-vars */
import { useState, useEffect, useCallback, useRef } from 'react'
import { Alert, alertService } from '../services/alertService'
import { signalrService, AlertRealTimeEvent, AlertAcknowledgedEvent, AlertResolvedEvent, AlertEscalatedEvent } from '../services/signalrService'

export interface AlertWithMetadata extends Alert {
  isNew?: boolean
  hasEscalated?: boolean
  lastUpdated?: string
}

export interface UseAlertsRealTimeOptions {
  enableNotifications?: boolean
  enableSound?: boolean
  autoRefreshInterval?: number
}

export const useAlertsRealTime = (options: UseAlertsRealTimeOptions = {}) => {
  const {
    enableSound = true,
    autoRefreshInterval = 30000
  } = options

  const [alerts, setAlerts] = useState<AlertWithMetadata[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [isConnected, setIsConnected] = useState(false)
  const [newAlertCount, setNewAlertCount] = useState(0)

  const alertIdsRef = useRef<Set<string>>(new Set())
  const lastUpdatedRef = useRef<Record<string, string>>({})

  // Fetch alerts from API
  const fetchAlerts = useCallback(async () => {
    try {
      setLoading(true)
      const data = await alertService.getAlerts()
      setAlerts(
        data.map((alert) => ({
          ...alert,
          isNew: !alertIdsRef.current.has(alert.id),
          lastUpdated: new Date().toISOString()
        }))
      )

      // Update tracking
      data.forEach((alert) => {
        alertIdsRef.current.add(alert.id)
        lastUpdatedRef.current[alert.id] = new Date().toISOString()
      })

      setError(null)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to fetch alerts')
      console.error('Error fetching alerts:', err)
    } finally {
      setLoading(false)
    }
  }, [])

    // Play notification sound
    const playNotificationSound = useCallback(() => {
        try {
            // Use Web Audio API to play a notification sound
            const AudioContextClass = window.AudioContext || (window as unknown as Record<string, unknown>).webkitAudioContext as typeof window.AudioContext
            const audioContext = new AudioContextClass()
            const oscillator = audioContext.createOscillator()
            const gainNode = audioContext.createGain()

            oscillator.connect(gainNode)
            gainNode.connect(audioContext.destination)

            // Alert sound: two beeps
            oscillator.frequency.value = 800
            gainNode.gain.setValueAtTime(0.3, audioContext.currentTime)
            oscillator.start(audioContext.currentTime)
            oscillator.stop(audioContext.currentTime + 0.1)

            oscillator.start(audioContext.currentTime + 0.15)
            oscillator.stop(audioContext.currentTime + 0.25)
        } catch (err) {
            console.warn('Could not play notification sound:', err)
        }
    }, [])

  // Handle real-time alert created
  const handleAlertCreated = useCallback((event: AlertRealTimeEvent) => {
    console.log('Real-time alert created:', event)

    setAlerts((prev) => {
      const newAlert: AlertWithMetadata = {
        id: event.alertId,
        resourceId: event.sourceService || 'Unknown',
        severity: event.severity,
        title: event.title,
        message: event.title,
        status: 'open',
        createdAt: event.createdAtUtc,
        isNew: true,
        lastUpdated: new Date().toISOString()
      }
      return [newAlert, ...prev]
    })

    alertIdsRef.current.add(event.alertId)
    setNewAlertCount((prev) => prev + 1)

    if (enableSound) {
      playNotificationSound()
    }
  }, [enableSound, playNotificationSound])

  // Handle real-time alert acknowledged
  const handleAlertAcknowledged = useCallback((event: AlertAcknowledgedEvent) => {
    console.log('Real-time alert acknowledged:', event)

    setAlerts((prev) =>
      prev.map((alert) =>
        alert.id === event.alertId
          ? {
              ...alert,
              status: 'acknowledged',
              lastUpdated: new Date().toISOString()
            }
          : alert
      )
    )

    lastUpdatedRef.current[event.alertId] = new Date().toISOString()
  }, [])

  // Handle real-time alert resolved
  const handleAlertResolved = useCallback((event: AlertResolvedEvent) => {
    console.log('Real-time alert resolved:', event)

    setAlerts((prev) =>
      prev
        .map((alert) =>
          alert.id === event.alertId
            ? {
                ...alert,
                status: 'resolved' as const,
                lastUpdated: new Date().toISOString()
              }
            : alert
        )
        .filter((alert) => alert.status !== 'resolved') // Remove resolved alerts after animation
    )

    lastUpdatedRef.current[event.alertId] = new Date().toISOString()
  }, [])

  // Handle real-time alert escalated
  const handleAlertEscalated = useCallback((event: AlertEscalatedEvent) => {
    console.log('Real-time alert escalated:', event)

    setAlerts((prev) =>
      prev.map((alert) =>
        alert.id === event.alertId
          ? {
              ...alert,
              severity: event.severity,
              hasEscalated: true,
              lastUpdated: new Date().toISOString()
            }
          : alert
      )
    )

    lastUpdatedRef.current[event.alertId] = new Date().toISOString()

    if (enableSound) {
      playNotificationSound()
    }
  }, [enableSound, playNotificationSound])

  // Handle local acknowledge
  const acknowledge = useCallback(async (alertId: string) => {
    try {
      await alertService.acknowledgeAlert(alertId)
      handleAlertAcknowledged({
        alertId,
        acknowledgedByUserId: localStorage.getItem('userId') || 'Unknown',
        acknowledgedAtUtc: new Date().toISOString()
      })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to acknowledge alert')
    }
  }, [handleAlertAcknowledged])

  // Handle local resolve
  const resolve = useCallback(async (alertId: string) => {
    try {
      await alertService.resolveAlert(alertId)
      handleAlertResolved({
        alertId,
        resolvedByUserId: localStorage.getItem('userId') || 'Unknown',
        resolutionNotes: '',
        resolvedAtUtc: new Date().toISOString()
      })
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to resolve alert')
    }
  }, [handleAlertResolved])

  // Initialize connections and subscriptions
  useEffect(() => {
    const initializeRealTime = async () => {
      try {
        // Connect to SignalR
        await signalrService.connect()
        setIsConnected(true)

        // Subscribe to real-time events
        signalrService.onAlertCreated(handleAlertCreated)
        signalrService.onAlertAcknowledged(handleAlertAcknowledged)
        signalrService.onAlertResolved(handleAlertResolved)
        signalrService.onAlertEscalated(handleAlertEscalated)

        // Fetch initial alerts
        await fetchAlerts()
      } catch (err) {
        console.error('Failed to initialize real-time alerts:', err)
        setIsConnected(false)
        // Fall back to periodic polling
        await fetchAlerts()
      }
    }

    initializeRealTime()

    // Fallback: periodic refresh even with SignalR
    const pollInterval = setInterval(fetchAlerts, autoRefreshInterval)

    return () => {
      clearInterval(pollInterval)
    }
  }, [fetchAlerts, handleAlertCreated, handleAlertAcknowledged, handleAlertResolved, handleAlertEscalated, autoRefreshInterval])

  // Clear new alert flag after 5 seconds
  useEffect(() => {
    if (newAlertCount > 0) {
      const timer = setTimeout(() => {
        setAlerts((prev) =>
          prev.map((alert) => ({
            ...alert,
            isNew: false
          }))
        )
        setNewAlertCount(0)
      }, 5000)

      return () => clearTimeout(timer)
    }
  }, [newAlertCount])

  return {
    alerts,
    loading,
    error,
    isConnected,
    newAlertCount,
    acknowledge,
    resolve
  }
}

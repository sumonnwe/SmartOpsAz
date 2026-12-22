import { useState, useCallback } from 'react'
import { AlertNotificationData } from '../features/dashboard/components/AlertNotification'

export interface NotificationQueue {
  id: string
  data: AlertNotificationData
  timestamp: number
}

export const useAlertNotifications = () => {
  const [notifications, setNotifications] = useState<NotificationQueue[]>([])
  const [visibleNotificationId, setVisibleNotificationId] = useState<string | null>(null)

  // Add notification to queue
  const addNotification = useCallback((data: AlertNotificationData) => {
    const id = `${data.alertId}-${Date.now()}`

    setNotifications((prev) => [
      ...prev,
      {
        id,
        data,
        timestamp: Date.now()
      }
    ])

    // Show first notification if none visible
    setVisibleNotificationId((prev) => prev || id)

    return id
  }, [])

  // Handle notification close
  const handleNotificationClose = useCallback(() => {
    setNotifications((prevNotifs) => {
      const remaining = prevNotifs.filter((n) => n.id !== visibleNotificationId)
      
      if (remaining.length > 0) {
        setVisibleNotificationId(remaining[0].id)
      } else {
        setVisibleNotificationId(null)
      }
      
      return remaining
    })
  }, [visibleNotificationId])

  // Get current visible notification
  const currentNotification = notifications.find((n) => n.id === visibleNotificationId)

  return {
    notifications,
    currentNotification,
    addNotification,
    handleNotificationClose,
    hasNotifications: notifications.length > 0
  }
}

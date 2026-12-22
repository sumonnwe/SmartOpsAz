import React, { useState, useEffect } from 'react'
import {
  Snackbar,
  Alert,
  AlertTitle,
  Box,
  Chip,
  Stack,
  IconButton
} from '@mui/material'
import CloseIcon from '@mui/icons-material/Close'
import ErrorIcon from '@mui/icons-material/Error'
import WarningIcon from '@mui/icons-material/Warning'
import InfoIcon from '@mui/icons-material/Info'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'

export type AlertNotificationType = 'created' | 'acknowledged' | 'resolved' | 'escalated'

export interface AlertNotificationData {
  type: AlertNotificationType
  alertId: string
  title: string
  severity: 'critical' | 'warning' | 'info'
  message?: string
  userId?: string
}

interface AlertNotificationProps {
  notification: AlertNotificationData
  open: boolean
  onClose: () => void
  autoCloseDuration?: number
}

export const AlertNotification: React.FC<AlertNotificationProps> = ({
  notification,
  open,
  onClose,
  autoCloseDuration = 6000
}) => {
  const [internalOpen, setInternalOpen] = useState(open)

  useEffect(() => {
    setInternalOpen(open)
  }, [open])

  const handleClose = () => {
    setInternalOpen(false)
    onClose()
  }

  const getSeverityColor = (severity: string): 'error' | 'warning' | 'info' | 'success' => {
    switch (severity) {
      case 'critical':
        return 'error'
      case 'warning':
        return 'warning'
      default:
        return 'info'
    }
  }

  const getSeverityIcon = (severity: string) => {
    switch (severity) {
      case 'critical':
        return <ErrorIcon />
      case 'warning':
        return <WarningIcon />
      default:
        return <InfoIcon />
    }
  }

  const getNotificationTitle = () => {
    switch (notification.type) {
      case 'created':
        return `?? New ${notification.severity} Alert`
      case 'acknowledged':
        return '? Alert Acknowledged'
      case 'resolved':
        return '? Alert Resolved'
      case 'escalated':
        return '? Alert Escalated'
      default:
        return 'Alert Update'
    }
  }

  const getNotificationMessage = () => {
    switch (notification.type) {
      case 'created':
        return notification.title
      case 'acknowledged':
        return `Alert acknowledged by ${notification.userId || 'user'}`
      case 'resolved':
        return `Alert resolved by ${notification.userId || 'system'}`
      case 'escalated':
        return `Alert escalated due to timeout: ${notification.title}`
      default:
        return notification.message || notification.title
    }
  }

  return (
    <Snackbar
      open={internalOpen}
      autoHideDuration={autoCloseDuration}
      onClose={handleClose}
      anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
      sx={{ zIndex: 9999 }}
    >
      <Alert
        onClose={handleClose}
        severity={getSeverityColor(notification.severity)}
        icon={getSeverityIcon(notification.severity)}
        action={
          <IconButton
            size="small"
            aria-label="close"
            color="inherit"
            onClick={handleClose}
          >
            <CloseIcon fontSize="small" />
          </IconButton>
        }
        sx={{
          minWidth: 300,
          boxShadow: 2,
          animation: notification.type === 'created' ? 'slideIn 0.3s ease-in-out' : 'none',
          '@keyframes slideIn': {
            from: {
              transform: 'translateX(400px)',
              opacity: 0
            },
            to: {
              transform: 'translateX(0)',
              opacity: 1
            }
          }
        }}
      >
        <Stack spacing={1}>
          <AlertTitle sx={{ fontWeight: 'bold' }}>
            {getNotificationTitle()}
          </AlertTitle>

          <Box>
            <Box sx={{ mb: 1, fontSize: '0.9rem' }}>
              {getNotificationMessage()}
            </Box>

            {/* Alert metadata chips */}
            <Stack direction="row" spacing={0.5} sx={{ mt: 1, flexWrap: 'wrap', gap: 0.5 }}>
              <Chip
                size="small"
                label={`ID: ${notification.alertId.substring(0, 8)}`}
                variant="outlined"
              />
              {notification.type === 'escalated' && (
                <Chip
                  size="small"
                  icon={<TrendingUpIcon />}
                  label="Escalated"
                  color="warning"
                  variant="outlined"
                />
              )}
              <Chip
                size="small"
                label={notification.severity.toUpperCase()}
                color={getSeverityColor(notification.severity)}
                variant="filled"
              />
            </Stack>
          </Box>
        </Stack>
      </Alert>
    </Snackbar>
  )
}

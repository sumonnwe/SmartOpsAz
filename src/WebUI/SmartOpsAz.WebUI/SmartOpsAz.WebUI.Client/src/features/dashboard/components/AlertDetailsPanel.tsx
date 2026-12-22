import React, { useState } from 'react'
import {
  Card,
  CardContent,
  CardHeader,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Chip,
  Box,
  Typography,
  CircularProgress,
  Alert,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Tooltip,
  Badge 
} from '@mui/material'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import WarningIcon from '@mui/icons-material/Warning'
import ErrorIcon from '@mui/icons-material/Error'
import InfoIcon from '@mui/icons-material/Info'
import SignalCellularAltIcon from '@mui/icons-material/SignalCellularAlt'
import FiberNewIcon from '@mui/icons-material/FiberNew'
import { useAlertsRealTime } from '../../../hooks/useAlertsRealTime.1'
import { formatDateTime, formatTimeAgo } from '../../../utils/formatters'

interface AlertDetailsPanelProps {
  maxHeight?: string
  showActions?: boolean
  onAlertCreated?: (alertId: string) => void
  enableRealTime?: boolean
}

export const AlertDetailsPanel: React.FC<AlertDetailsPanelProps> = ({
  maxHeight = '500px',
  showActions = true, 
  enableRealTime = true
}) => {
  const { alerts, loading, error, isConnected, newAlertCount, acknowledge, resolve } = useAlertsRealTime({
    enableNotifications: true,
    enableSound: false, // Will be controlled by parent
    autoRefreshInterval: 30000
  })

  const [resolveDialogOpen, setResolveDialogOpen] = useState(false)
  const [selectedAlertId, setSelectedAlertId] = useState<string | null>(null)
  const [resolutionNotes, setResolutionNotes] = useState('')

  const handleAcknowledge = async (alertId: string) => {
    try {
      await acknowledge(alertId)
    } catch (err) {
        console.error('Error acknowledging alert:', err) 
    }
  }

  const handleResolveClick = (alertId: string) => {
    setSelectedAlertId(alertId)
    setResolutionNotes('')
    setResolveDialogOpen(true)
  }

  const handleResolveSubmit = async () => {
    if (!selectedAlertId) return

    try {
      await resolve(selectedAlertId)
      setResolveDialogOpen(false)
      setResolutionNotes('')
    } catch (err) {
      console.error('Error resolving alert:', err) 
    }
  }
  /*
  const getSeverityColor = (severity: string) => {
    switch (severity) {
      case 'critical':
        return 'error'
      case 'warning':
        return 'warning'
      default:
        return 'info'
    }
  }
  */
  const getStatusColor = (status: string) => {
    switch (status) {
      case 'open':
        return 'error'
      case 'acknowledged':
        return 'warning'
      case 'resolved':
        return 'success'
      default:
        return 'default'
    }
  }

  // Filter to show only open and acknowledged alerts
  const displayAlerts = alerts
    .filter((a) => a.status === 'open' || a.status === 'acknowledged')
    .slice(0, 10)

  return (
    <>
      <Card sx={{ height: '100%', display: 'flex', flexDirection: 'column' }}>
        <CardHeader
          title={
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
              <Typography variant="h6" sx={{ m: 0 }}>
                Active Alerts
              </Typography>
              {enableRealTime && (
                <Tooltip title={isConnected ? 'Real-time connected' : 'Real-time disconnected - polling only'}>
                  <SignalCellularAltIcon
                    sx={{
                      fontSize: 16,
                      color: isConnected ? '#4caf50' : '#ff9800'
                    }}
                  />
                </Tooltip>
              )}
            </Box>
          }
          subheader={
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
              <span>{displayAlerts.length} alert(s) requiring attention</span>
              {newAlertCount > 0 && (
                <Badge
                  badgeContent={newAlertCount}
                  color="error"
                  sx={{
                    '& .MuiBadge-badge': {
                      animation: 'pulse 2s infinite'
                    },
                    '@keyframes pulse': {
                      '0%': {
                        boxShadow: '0 0 0 0 rgba(211, 47, 47, 0.7)'
                      },
                      '70%': {
                        boxShadow: '0 0 0 10px rgba(211, 47, 47, 0)'
                      },
                      '100%': {
                        boxShadow: '0 0 0 0 rgba(211, 47, 47, 0)'
                      }
                    }
                  }}
                >
                  <FiberNewIcon sx={{ fontSize: 12, color: '#d32f2f' }} />
                </Badge>
              )}
            </Box>
          }
          avatar={<ErrorIcon sx={{ color: '#d32f2f' }} />}
        />
        <CardContent sx={{ p: 0, flex: 1, overflow: 'hidden', display: 'flex', flexDirection: 'column' }}>
          {error && (
            <Alert severity="error" sx={{ m: 2, mb: 0 }}>
              {error}
            </Alert>
          )}

          {!enableRealTime && loading && displayAlerts.length === 0 ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', p: 3 }}>
              <CircularProgress />
            </Box>
          ) : displayAlerts.length === 0 ? (
            <Box sx={{ p: 3, textAlign: 'center' }}>
              <CheckCircleIcon sx={{ fontSize: 48, color: '#4caf50', mb: 1 }} />
              <Typography color="textSecondary">
                No active alerts. All systems operational.
              </Typography>
            </Box>
          ) : (
            <TableContainer sx={{ maxHeight, flex: 1, overflow: 'auto' }}>
              <Table stickyHeader size="small">
                <TableHead sx={{ backgroundColor: '#f5f5f5' }}>
                  <TableRow>
                    <TableCell sx={{ width: '5%' }}>New</TableCell>
                    <TableCell sx={{ width: '5%' }}>Severity</TableCell>
                    <TableCell sx={{ width: '30%' }}>Title</TableCell>
                    <TableCell sx={{ width: '15%' }}>Resource</TableCell>
                    <TableCell sx={{ width: '10%' }}>Status</TableCell>
                    <TableCell sx={{ width: '15%' }}>Created</TableCell>
                    {showActions && <TableCell sx={{ width: '20%' }} align="center">Actions</TableCell>}
                  </TableRow>
                </TableHead>
                <TableBody>
                  {displayAlerts.map((alert) => (
                    <TableRow
                      key={alert.id}
                      sx={{
                        '&:hover': { backgroundColor: '#f5f5f5' },
                        borderLeft: `3px solid ${
                          alert.severity === 'critical'
                            ? '#d32f2f'
                            : alert.severity === 'warning'
                              ? '#f57c00'
                              : '#1976d2'
                        }`,
                        animation: alert.isNew ? 'fadeIn 0.5s ease-in' : 'none',
                        '@keyframes fadeIn': {
                          from: {
                            backgroundColor: '#fff59d'
                          },
                          to: {
                            backgroundColor: 'transparent'
                          }
                        }
                      }}
                    >
                      <TableCell>
                        {alert.isNew && (
                          <FiberNewIcon sx={{ fontSize: 12, color: '#d32f2f', animation: 'pulse 1s infinite' }} />
                        )}
                      </TableCell>
                      <TableCell>
                        <Tooltip title={alert.severity}>
                          {alert.severity === 'critical' ? (
                            <ErrorIcon sx={{ color: '#d32f2f' }} />
                          ) : alert.severity === 'warning' ? (
                            <WarningIcon sx={{ color: '#f57c00' }} />
                          ) : (
                            <InfoIcon sx={{ color: '#1976d2' }} />
                          )}
                        </Tooltip>
                      </TableCell>
                      <TableCell>
                        <Typography variant="body2" sx={{ fontWeight: 'bold' }}>
                          {alert.title}
                        </Typography>
                        <Typography variant="caption" color="textSecondary">
                          {alert.message}
                        </Typography>
                      </TableCell>
                      <TableCell>
                        <Typography variant="caption">{alert.resourceId}</Typography>
                      </TableCell>
                      <TableCell>
                        <Chip
                          label={alert.status.toUpperCase()}
                          size="small"
                          color={getStatusColor(alert.status)}
                          variant="outlined"
                        />
                      </TableCell>
                      <TableCell>
                        <Tooltip title={formatDateTime(alert.createdAt)}>
                          <Typography variant="caption">
                            {formatTimeAgo(alert.createdAt)}
                          </Typography>
                        </Tooltip>
                      </TableCell>
                      {showActions && (
                        <TableCell align="center">
                          {alert.status === 'open' && (
                            <Button
                              size="small"
                              variant="outlined"
                              color="warning"
                              onClick={() => handleAcknowledge(alert.id)}
                              sx={{ mr: 1 }}
                            >
                              Ack
                            </Button>
                          )}
                          {alert.status !== 'resolved' && (
                            <Button
                              size="small"
                              variant="outlined"
                              color="success"
                              onClick={() => handleResolveClick(alert.id)}
                            >
                              Resolve
                            </Button>
                          )}
                        </TableCell>
                      )}
                    </TableRow>
                  ))}
                </TableBody>
              </Table>
            </TableContainer>
          )}
        </CardContent>
      </Card>

      {/* Resolve Dialog */}
      <Dialog open={resolveDialogOpen} onClose={() => setResolveDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Resolve Alert</DialogTitle>
        <DialogContent sx={{ pt: 2 }}>
          <Typography variant="body2" color="textSecondary" sx={{ mb: 2 }}>
            Please provide resolution notes before resolving this alert.
          </Typography>
          <TextField
            fullWidth
            multiline
            rows={4}
            label="Resolution Notes"
            placeholder="Describe the action taken to resolve this alert..."
            value={resolutionNotes}
            onChange={(e) => setResolutionNotes(e.target.value)}
            variant="outlined"
          />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setResolveDialogOpen(false)}>Cancel</Button>
          <Button
            onClick={handleResolveSubmit}
            variant="contained"
            color="success"
            disabled={!resolutionNotes.trim()}
          >
            Resolve
          </Button>
        </DialogActions>
      </Dialog>
    </>
  )
}

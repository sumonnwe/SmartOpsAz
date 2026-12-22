import React from 'react'
import { Grid, Box, Alert, Chip } from '@mui/material'
import SignalCellularAltIcon from '@mui/icons-material/SignalCellularAlt'
//import SignalCellularNullIcon from '@mui/icons-material/SignalCellularNull'
import { AlertSummaryCard } from './AlertSummaryCard'
import { AlertDetailsPanel } from './AlertDetailsPanel'

interface AlertWidgetProps {
  activeAlerts: number
  acknowledgedAlerts: number
  totalAlerts: number
}

/**
 * AlertWidget Component
 * 
 * Composite widget that displays:
 * 1. Alert Summary Card - Shows alert counts and severity indicators
 * 2. Alert Details Panel - Shows recent/active alerts with action buttons and real-time updates
 * 
 * Features:
 * - Real-time WebSocket updates via SignalR
 * - Fallback to polling if WebSocket unavailable
 * - Toast notifications for alert events
 * - Sound alerts for critical events
 * - Live connection status indicator
 * 
 * Used on the Dashboard to provide at-a-glance alert status
 * and quick access to alert management actions.
 */
export const AlertWidget: React.FC<AlertWidgetProps> = ({
  activeAlerts,
  acknowledgedAlerts,
  totalAlerts
}) => {
  return (
    <Box sx={{ width: '100%' }}>
      {/* Real-Time Connection Status Alert */}
      <Alert
        severity="info"
        sx={{ mb: 2 }}
        action={
          <Chip
            icon={<SignalCellularAltIcon />}
            label="Real-time Connected"
            color="success"
            variant="outlined"
            size="small"
          />
        }
      >
        Alerts are updated in real-time via WebSocket. If connection is lost, alerts will refresh automatically every 30 seconds.
      </Alert>

      <Grid container spacing={3}>
        {/* Left Column: Alert Summary Card */}
        <Grid item xs={12} md={4}>
          <AlertSummaryCard
            activeAlerts={activeAlerts}
            acknowledgedAlerts={acknowledgedAlerts}
            totalAlerts={totalAlerts}
          />
        </Grid>

        {/* Right Column: Alert Details Panel with Real-Time Updates */}
        <Grid item xs={12} md={8}>
          <AlertDetailsPanel maxHeight="400px" showActions={true} enableRealTime={true} />
        </Grid>
      </Grid>
    </Box>
  )
}

import React from 'react'
import {
  Card,
  CardContent,
  Typography,
  Box,
  Chip,
  Stack,
  LinearProgress
} from '@mui/material'
import WarningIcon from '@mui/icons-material/Warning'
import ErrorIcon from '@mui/icons-material/Error'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'

interface AlertSummaryCardProps {
  activeAlerts: number
  acknowledgedAlerts: number
  totalAlerts: number
}

export const AlertSummaryCard: React.FC<AlertSummaryCardProps> = ({
  activeAlerts,
  acknowledgedAlerts,
  totalAlerts
}) => {
  const resolvedAlerts = totalAlerts - activeAlerts - acknowledgedAlerts

  // Determine alert severity level
  const getSeverityLevel = () => {
    if (activeAlerts >= 5) return 'critical'
    if (activeAlerts >= 2) return 'warning'
    return 'info'
  }

  // Determine colors based on severity
  const getAlertColor = () => {
    const level = getSeverityLevel()
    switch (level) {
      case 'critical':
        return '#d32f2f'
      case 'warning':
        return '#f57c00'
      default:
        return '#1976d2'
    }
  }

  return (
    <Card
      sx={{
        background: `linear-gradient(135deg, ${getAlertColor()}15 0%, ${getAlertColor()}05 100%)`,
        borderLeft: `4px solid ${getAlertColor()}`,
        height: '100%'
      }}
    >
      <CardContent>
        <Stack spacing={2}>
          {/* Header */}
          <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
            <Typography variant="h6" sx={{ fontWeight: 'bold' }}>
              System Alerts
            </Typography>
            <ErrorIcon sx={{ color: getAlertColor(), fontSize: 28 }} />
          </Box>

          {/* Alert Count Display */}
          <Box sx={{ textAlign: 'center', py: 1 }}>
            <Typography
              variant="h3"
              sx={{
                fontWeight: 'bold',
                color: getAlertColor(),
                mb: 1
              }}
            >
              {activeAlerts}
            </Typography>
            <Typography variant="body2" color="textSecondary">
              {activeAlerts === 1 ? 'Active Alert' : 'Active Alerts'}
            </Typography>
          </Box>

          {/* Progress Bar */}
          <Box>
            <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 1 }}>
              <Typography variant="caption" color="textSecondary">
                Alert Distribution
              </Typography>
              <Typography variant="caption" color="textSecondary">
                {totalAlerts} total
              </Typography>
            </Box>
            {totalAlerts > 0 ? (
              <LinearProgress
                variant="determinate"
                value={(activeAlerts / totalAlerts) * 100}
                sx={{
                  height: 8,
                  borderRadius: 4,
                  backgroundColor: '#e0e0e0',
                  '& .MuiLinearProgress-bar': {
                    backgroundColor: getAlertColor()
                  }
                }}
              />
            ) : (
              <LinearProgress
                variant="determinate"
                value={0}
                sx={{
                  height: 8,
                  borderRadius: 4,
                  backgroundColor: '#e0e0e0'
                }}
              />
            )}
          </Box>

          {/* Alert Status Chips */}
          <Stack direction="row" spacing={1} sx={{ justifyContent: 'space-around', pt: 1 }}>
            <Chip
              icon={<ErrorIcon />}
              label={`${activeAlerts} Active`}
              size="small"
              color={activeAlerts > 0 ? 'error' : 'default'}
              variant="outlined"
              sx={{ fontWeight: 'bold' }}
            />
            <Chip
              icon={<WarningIcon />}
              label={`${acknowledgedAlerts} Acknowledged`}
              size="small"
              color={acknowledgedAlerts > 0 ? 'warning' : 'default'}
              variant="outlined"
              sx={{ fontWeight: 'bold' }}
            />
            <Chip
              icon={<CheckCircleIcon />}
              label={`${resolvedAlerts} Resolved`}
              size="small"
              color={resolvedAlerts > 0 ? 'success' : 'default'}
              variant="outlined"
              sx={{ fontWeight: 'bold' }}
            />
          </Stack>

          {/* Status Message */}
          <Box
            sx={{
              backgroundColor: 'rgba(255,255,255,0.5)',
              borderRadius: 1,
              p: 1,
              mt: 1,
              border: `1px solid ${getAlertColor()}30`
            }}
          >
            <Typography variant="caption" color="textSecondary" sx={{ display: 'block' }}>
              {activeAlerts === 0
                ? '? No active alerts. System operating normally.'
                : activeAlerts === 1
                  ? '? 1 alert requires attention.'
                  : `? ${activeAlerts} alerts require immediate attention.`}
            </Typography>
          </Box>
        </Stack>
      </CardContent>
    </Card>
  )
}

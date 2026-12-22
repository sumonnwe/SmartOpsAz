import React from 'react'
import { Box, Stack } from '@mui/material'
import { useToast } from '../contexts/ToastContext'
import { ToastDisplay } from './ToastDisplay'

/**
 * ToastContainer Component
 * 
 * Displays all active toast notifications in a stack.
 * Should be rendered once at the top level of your app layout.
 * 
 * Usage:
 * <ToastContainer />
 */
export const ToastContainer: React.FC = () => {
  const { toasts, removeToast } = useToast()

  if (toasts.length === 0) {
    return null
  }

  return (
    <Box
      sx={{
        position: 'fixed',
        top: 0,
        right: 0,
        pointerEvents: 'none',
        zIndex: 9999
      }}
    >
      <Stack
        spacing={1}
        sx={{
          p: 2,
          pointerEvents: 'auto',
          maxWidth: 500
        }}
      >
        {toasts.map((toast) => (
          <ToastDisplay
            key={toast.id}
            toast={toast}
            onClose={() => removeToast(toast.id)}
          />
        ))}
      </Stack>
    </Box>
  )
}

import React from 'react'
import {
  Snackbar,
  Alert,
  AlertTitle,
  Box,
  Stack,
  IconButton,
  Slide,
  SlideProps
} from '@mui/material'
import CloseIcon from '@mui/icons-material/Close'
import { Toast } from '../contexts/ToastContext'

interface ToastDisplayProps {
  toast: Toast
  onClose: () => void
}

// Slide animation from right
const SlideTransition = (props: SlideProps) => <Slide {...props} direction="left" />

export const ToastDisplay: React.FC<ToastDisplayProps> = ({ toast, onClose }) => {
  return (
    <Snackbar
      key={toast.id}
      open={true}
      autoHideDuration={toast.duration}
      onClose={onClose}
      anchorOrigin={{ vertical: 'top', horizontal: 'right' }}
      TransitionComponent={SlideTransition}
      sx={{
        '& .MuiSnackbarContent-root': {
          minWidth: 300,
          boxShadow: 3
        }
      }}
    >
      <Alert
        onClose={onClose}
        severity={toast.type}
        variant="filled"
        action={
          <IconButton
            size="small"
            aria-label="close"
            color="inherit"
            onClick={onClose}
          >
            <CloseIcon fontSize="small" />
          </IconButton>
        }
        sx={{
          width: '100%',
          minWidth: 300
        }}
      >
        <Stack spacing={0.5}>
          {toast.title && (
            <AlertTitle sx={{ fontWeight: 'bold' }}>
              {toast.title}
            </AlertTitle>
          )}
          <Box sx={{ fontSize: '0.9rem' }}>
            {toast.message}
          </Box>
        </Stack>
      </Alert>
    </Snackbar>
  )
}

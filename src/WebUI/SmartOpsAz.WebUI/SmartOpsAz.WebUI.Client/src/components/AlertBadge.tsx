import React from 'react'
import './AlertBadge.css'

interface AlertBadgeProps {
  count: number
  severity?: 'critical' | 'warning' | 'info'
}

export const AlertBadge: React.FC<AlertBadgeProps> = ({ count, severity = 'info' }) => {
  if (count === 0) return null

  return (
    <span className={`alert-badge alert-badge-${severity}`}>
      {count}
    </span>
  )
}
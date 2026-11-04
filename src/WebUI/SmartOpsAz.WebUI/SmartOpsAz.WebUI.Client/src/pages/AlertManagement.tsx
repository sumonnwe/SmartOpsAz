import React, { useState } from 'react'
import { useAlerts } from '../hooks/useAlerts'
import { AlertBadge } from '../components/AlertBadge'
import './AlertManagement.css'

export const AlertManagement: React.FC = () => {
    const { alerts, loading, error, acknowledge, resolve } = useAlerts()
    const [filter, setFilter] = useState<'all' | 'open' | 'acknowledged' | 'resolved'>('all')

    const filteredAlerts = alerts.filter((alert) => {
        if (filter === 'all') return true
        return alert.status === filter
    })

    const criticalCount = alerts.filter((a) => a.severity === 'critical' && a.status === 'open').length
    const warningCount = alerts.filter((a) => a.severity === 'warning' && a.status === 'open').length

    if (loading) return <div className="alert-management-loading">Loading alerts...</div>

    return (
        <div className="alert-management">
            <div className="alert-management-header">
                <h1>Alert Management</h1>
                <div className="alert-badges">
                    <AlertBadge count={criticalCount} severity="critical" />
                    <AlertBadge count={warningCount} severity="warning" />
                </div>
            </div>

            {error && <div className="alert-error">{error}</div>}

            <div className="alert-filters">
                <button
                    className={`filter-btn ${filter === 'all' ? 'active' : ''}`}
                    onClick={() => setFilter('all')}
                >
                    All ({alerts.length})
                </button>
                <button
                    className={`filter-btn ${filter === 'open' ? 'active' : ''}`}
                    onClick={() => setFilter('open')}
                >
                    Open ({alerts.filter((a) => a.status === 'open').length})
                </button>
                <button
                    className={`filter-btn ${filter === 'acknowledged' ? 'active' : ''}`}
                    onClick={() => setFilter('acknowledged')}
                >
                    Acknowledged ({alerts.filter((a) => a.status === 'acknowledged').length})
                </button>
                <button
                    className={`filter-btn ${filter === 'resolved' ? 'active' : ''}`}
                    onClick={() => setFilter('resolved')}
                >
                    Resolved ({alerts.filter((a) => a.status === 'resolved').length})
                </button>
            </div>

            <div className="alerts-table-container">
                <table className="alerts-table">
                    <thead>
                        <tr>
                            <th>Alert ID</th>
                            <th>Severity</th>
                            <th>Title</th>
                            <th>Resource</th>
                            <th>Message</th>
                            <th>Status</th>
                            <th>Created At</th>
                            <th>Actions</th>
                        </tr>
                    </thead>
                    <tbody>
                        {filteredAlerts.map((alert) => (
                            <tr key={alert.id} className={`alert-row alert-${alert.severity}`}>
                                <td className="alert-id">{alert.id.substring(0, 8)}...</td>
                                <td>
                                    <span className={`severity-badge severity-${alert.severity}`}>
                                        {alert.severity.toUpperCase()}
                                    </span>
                                </td>
                                <td className="alert-title">{alert.title}</td>
                                <td>{alert.resourceId}</td>
                                <td className="alert-message">{alert.message}</td>
                                <td>
                                    <span className={`status-badge status-${alert.status}`}>
                                        {alert.status}
                                    </span>
                                </td>
                                <td>{new Date(alert.createdAt).toLocaleString()}</td>
                                <td className="alert-actions">
                                    {alert.status === 'open' && (
                                        <button
                                            className="action-btn acknowledge-btn"
                                            onClick={() => acknowledge(alert.id)}
                                            title="Acknowledge alert"
                                        >
                                            Ack
                                        </button>
                                    )}
                                    {alert.status !== 'resolved' && (
                                        <button
                                            className="action-btn resolve-btn"
                                            onClick={() => resolve(alert.id)}
                                            title="Resolve alert"
                                        >
                                            Resolve
                                        </button>
                                    )}
                                </td>
                            </tr>
                        ))}
                    </tbody>
                </table>
            </div>

            {filteredAlerts.length === 0 && (
                <div className="no-alerts">
                    <p>No {filter !== 'all' ? filter : ''} alerts found</p>
                </div>
            )}
        </div>
    )
}
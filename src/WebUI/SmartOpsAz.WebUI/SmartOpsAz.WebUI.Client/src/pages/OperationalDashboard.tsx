import React, { useEffect, useState } from 'react'
import { dashboardService, DashboardSummary } from '../services/dashboardService'
import { useSignalR } from '../hooks/useSignalR'
import './OperationalDashboard.css'
import { AlertRealTimeEvent } from '../services/signalrService' // or appropriate path

export const OperationalDashboard: React.FC = () => {
    const [dashboard, setDashboard] = useState<DashboardSummary | null>(null)
    const [loading, setLoading] = useState(true)
    const [error, setError] = useState<string | null>(null)
    const { signalrService } = useSignalR()

    useEffect(() => {
        const fetchDashboard = async () => {
            try {
                setLoading(true)
                const data = await dashboardService.getDashboardSummary()
                setDashboard(data)
                setError(null)
            } catch (err) {
                setError(err instanceof Error ? err.message : 'Failed to fetch dashboard data')
            } finally {
                setLoading(false)
            }
        }

        fetchDashboard()
        const interval = setInterval(fetchDashboard, 30000)

        return () => clearInterval(interval)
    }, [])

    // Setup SignalR listeners
    useEffect(() => {
        signalrService.onDeviceStatusChanged((deviceId: string, status: string) => {
            console.log(`Device ${deviceId} status changed to ${status}`)
            // Refetch dashboard to get updated counts
            dashboardService.getDashboardSummary().then(setDashboard)
        })

        signalrService.onAlertCreated((alert: AlertRealTimeEvent) => {
            console.log('New alert:', alert)
            dashboardService.getDashboardSummary().then(setDashboard)
        })

        signalrService.onTemperatureUpdate((zoneId: string, temperature: number) => {
            console.log(`Temperature update for zone ${zoneId}: ${temperature}°C`)
        })
    }, [signalrService])

    if (loading) return <div className="dashboard-loading">Loading dashboard...</div>
    if (!dashboard) return <div className="dashboard-error">Failed to load dashboard</div>

    const offlinePercentage = dashboard.totalDevices > 0
        ? Math.round((dashboard.offlineDevices / dashboard.totalDevices) * 100)
        : 0

    return (
        <div className="operational-dashboard">
            <div className="dashboard-header">
                <h1>Operational Dashboard</h1>
                {error && <div className="dashboard-error-banner">{error}</div>}
            </div>

            <div className="dashboard-grid">
                {/* Key Metrics */}
                <div className="metric-card critical">
                    <h3 className="metric-title">Active Alerts</h3>
                    <p className="metric-value">{dashboard.activeAlerts}</p>
                    <p className="metric-subtitle">Requires immediate attention</p>
                </div>

                <div className="metric-card warning">
                    <h3 className="metric-title">Maintenance Overdue</h3>
                    <p className="metric-value">{dashboard.maintenanceOverdue}</p>
                    <p className="metric-subtitle">Devices needing service</p>
                </div>

                <div className="metric-card info">
                    <h3 className="metric-title">Total Devices</h3>
                    <p className="metric-value">{dashboard.totalDevices}</p>
                    <p className="metric-subtitle">Connected & Monitored</p>
                </div>

                {/* Device Status */}
                <div className="metric-card success">
                    <h3 className="metric-title">Online Devices</h3>
                    <p className="metric-value">{dashboard.onlineDevices}</p>
                    <div className="device-status-bar">
                        <div
                            className="device-status-fill online"
                            style={{ width: `${dashboard.totalDevices > 0 ? (dashboard.onlineDevices / dashboard.totalDevices) * 100 : 0}%` }}
                        />
                    </div>
                </div>

                <div className="metric-card danger">
                    <h3 className="metric-title">Offline Devices</h3>
                    <p className="metric-value">{dashboard.offlineDevices}</p>
                    <div className="device-status-bar">
                        <div
                            className="device-status-fill offline"
                            style={{ width: `${offlinePercentage}%` }}
                        />
                    </div>
                </div>
            </div>

            {/* Widgets Grid */}
            {dashboard.widgets && dashboard.widgets.length > 0 && (
                <div className="widgets-section">
                    <h2>Dashboard Widgets</h2>
                    <div className="widgets-grid">
                        {dashboard.widgets.map((widget) => (
                            <div key={widget.id} className="widget-card">
                                <h3 className="widget-title">{widget.title}</h3>
                                <div className="widget-content">
                                    {widget.type === 'chart' ? (
                                        <pre className="widget-data">{JSON.stringify(widget.data, null, 2)}</pre>
                                    ) : widget.type === 'list' && Array.isArray(widget.data) ? (
                                        <ul className="widget-list">
                                            {(widget.data as Record<string, unknown>[]).map((item: Record<string, unknown>, idx: number) => (
                                                <li key={idx}>{JSON.stringify(item)}</li>
                                            ))}
                                        </ul>
                                    ) : (
                                        <p className="widget-data">{JSON.stringify(widget.data)}</p>
                                    )}
                                </div>
                            </div>
                        ))}
                    </div>
                </div>
            )}

            {/* System Status */}
            <div className="system-status">
                <h2>System Status</h2>
                <div className="status-items">
                    <div className="status-item">
                        <span className="status-indicator online" />
                        <span className="status-label">All Systems Operational</span>
                    </div>
                    <div className="status-item">
                        <span className="status-indicator online" />
                        <span className="status-label">Real-time Updates Active</span>
                    </div>
                    <div className="status-item">
                        <span className={`status-indicator ${dashboard.activeAlerts > 0 ? 'alert' : 'online'}`} />
                        <span className="status-label">
                            {dashboard.activeAlerts > 0 ? `${dashboard.activeAlerts} Alert(s) Active` : 'No Active Alerts'}
                        </span>
                    </div>
                </div>
            </div>
        </div>
    )
}
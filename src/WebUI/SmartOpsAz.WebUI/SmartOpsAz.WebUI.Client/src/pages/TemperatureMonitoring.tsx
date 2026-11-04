import React, { useState, useEffect } from 'react'
import {
    LineChart,
    Line,
    BarChart,
    Bar,
    XAxis,
    YAxis,
    CartesianGrid,
    Tooltip,
    Legend,
    ResponsiveContainer
} from 'recharts'
import { useTemperatureData } from '../hooks/useTemperatureData'
import { environmentService, ExcursionHistory } from '../services/environmentService'
import './TemperatureMonitoring.css'

export const TemperatureMonitoring: React.FC = () => {
    const { data: readings, loading, error } = useTemperatureData()
    const [selectedZone, setSelectedZone] = useState<string | undefined>(undefined)
    const [excursionHistory, setExcursionHistory] = useState<ExcursionHistory[]>([])
    const [excursionLoading, setExcursionLoading] = useState(false)

    useEffect(() => {
        if (selectedZone) {
            const fetchExcursions = async () => {
                setExcursionLoading(true)
                try {
                    const data = await environmentService.getExcursionHistory(selectedZone)
                    setExcursionHistory(data)
                } catch (err) {
                    console.error('Failed to fetch excursion history:', err)
                } finally {
                    setExcursionLoading(false)
                }
            }

            fetchExcursions()
        }
    }, [selectedZone])

    const chartData = readings.map((r) => ({
        name: r.zoneId,
        temperature: r.currentTemperature,
        min: r.minThreshold,
        max: r.maxThreshold
    }))

    if (loading) return <div className="loading">Loading temperature data...</div>

    return (
        <div className="temperature-monitoring">
            <div className="monitoring-header">
                <h1>Temperature Monitoring Dashboard</h1>
                {error && <div className="error-message">{error}</div>}
            </div>

            <div className="zone-selector">
                <button
                    className={`zone-btn ${!selectedZone ? 'active' : ''}`}
                    onClick={() => setSelectedZone(undefined)}
                >
                    All Zones
                </button>
                {readings.map((r) => (
                    <button
                        key={r.zoneId}
                        className={`zone-btn ${selectedZone === r.zoneId ? 'active' : ''}`}
                        onClick={() => setSelectedZone(r.zoneId)}
                    >
                        {r.zoneId} ({r.currentTemperature}°C)
                    </button>
                ))}
            </div>

            <div className="charts-grid">
                <div className="chart-container">
                    <h2>Current Temperature Status</h2>
                    <ResponsiveContainer width="100%" height={300}>
                        <BarChart data={chartData}>
                            <CartesianGrid strokeDasharray="3 3" />
                            <XAxis dataKey="name" />
                            <YAxis />
                            <Tooltip />
                            <Legend />
                            <Bar dataKey="temperature" fill="#ef4444" name="Current" />
                            <Bar dataKey="min" fill="#3b82f6" name="Min Threshold" />
                            <Bar dataKey="max" fill="#f59e0b" name="Max Threshold" />
                        </BarChart>
                    </ResponsiveContainer>
                </div>

                {selectedZone && (
                    <div className="chart-container">
                        <h2>Excursion History - {selectedZone}</h2>
                        {excursionLoading ? (
                            <div className="loading-small">Loading history...</div>
                        ) : excursionHistory.length > 0 ? (
                            <ResponsiveContainer width="100%" height={300}>
                                <LineChart
                                    data={excursionHistory.map((e) => ({
                                        date: new Date(e.occurredAt).toLocaleDateString(),
                                        temperature: e.temperature,
                                        min: e.minThreshold,
                                        max: e.maxThreshold
                                    }))}
                                >
                                    <CartesianGrid strokeDasharray="3 3" />
                                    <XAxis dataKey="date" />
                                    <YAxis />
                                    <Tooltip />
                                    <Legend />
                                    <Line type="monotone" dataKey="temperature" stroke="#ef4444" name="Temperature" />
                                    <Line type="monotone" dataKey="min" stroke="#3b82f6" name="Min Threshold" strokeDasharray="5 5" />
                                    <Line type="monotone" dataKey="max" stroke="#f59e0b" name="Max Threshold" strokeDasharray="5 5" />
                                </LineChart>
                            </ResponsiveContainer>
                        ) : (
                            <div className="no-data">No excursions recorded</div>
                        )}
                    </div>
                )}
            </div>

            <div className="readings-table">
                <h2>Current Readings</h2>
                <table>
                    <thead>
                        <tr>
                            <th>Zone</th>
                            <th>Current Temperature</th>
                            <th>Min Threshold</th>
                            <th>Max Threshold</th>
                            <th>Status</th>
                        </tr>
                    </thead>
                    <tbody>
                        {readings
                            .filter((r) => !selectedZone || r.zoneId === selectedZone)
                            .map((reading) => {
                                const isNormal =
                                    reading.currentTemperature >= reading.minThreshold &&
                                    reading.currentTemperature <= reading.maxThreshold
                                return (
                                    <tr key={reading.zoneId} className={isNormal ? 'normal' : 'excursion'}>
                                        <td>{reading.zoneId}</td>
                                        <td className="temperature">{reading.currentTemperature.toFixed(2)}°C</td>
                                        <td>{reading.minThreshold.toFixed(2)}°C</td>
                                        <td>{reading.maxThreshold.toFixed(2)}°C</td>
                                        <td>
                                            <span className={`status ${isNormal ? 'normal' : 'warning'}`}>
                                                {isNormal ? '✓ Normal' : '⚠️ Excursion'}
                                            </span>
                                        </td>
                                    </tr>
                                )
                            })}
                    </tbody>
                </table>
            </div>
        </div>
    )
}
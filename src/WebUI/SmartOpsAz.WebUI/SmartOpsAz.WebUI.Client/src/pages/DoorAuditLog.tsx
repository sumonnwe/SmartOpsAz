import React, { useState } from 'react'
import { useDoorAuditLog } from '../hooks/useDoorAuditLog'
import { accessMonitoringService, DoorStatus } from '../services/accessMonitoringService'
import './DoorAuditLog.css'

export const DoorAuditLog: React.FC = () => {
  const [selectedDoor, setSelectedDoor] = useState<string>('')
  const [doors, setDoors] = useState<DoorStatus[]>([])
  const [doorsLoading, setDoorsLoading] = useState(true)
  const [pageNumber, setPageNumber] = useState(1)

  const { logs, loading: logsLoading, error } = useDoorAuditLog(selectedDoor, pageNumber, 50)

  React.useEffect(() => {
    const fetchDoors = async () => {
      try {
        const doorList = await accessMonitoringService.getAllDoorStatuses()
        setDoors(doorList)
        if (doorList.length > 0) {
          setSelectedDoor(doorList[0].id)
        }
      } catch (err) {
        console.error('Failed to fetch doors:', err)
      } finally {
        setDoorsLoading(false)
      }
    }

    fetchDoors()
  }, [])

  if (doorsLoading) return <div className="audit-log-loading">Loading doors...</div>

  const currentDoor = doors.find((d) => d.id === selectedDoor)
  const actionCounts = {
    opened: logs.filter((l) => l.action === 'opened').length,
    closed: logs.filter((l) => l.action === 'closed').length,
    locked: logs.filter((l) => l.action === 'locked').length,
    unlocked: logs.filter((l) => l.action === 'unlocked').length
  }

  return (
    <div className="door-audit-log">
      <div className="audit-log-header">
        <h1>Door Access Audit Log</h1>
        {error && <div className="audit-log-error">{error}</div>}
      </div>

      <div className="door-selection">
        <div className="door-selector">
          <label>Select Door:</label>
          <select value={selectedDoor} onChange={(e) => setSelectedDoor(e.target.value)}>
            {doors.map((door) => (
              <option key={door.id} value={door.id}>
                {door.name} - {door.status}
              </option>
            ))}
          </select>
        </div>

        {currentDoor && (
          <div className="door-info">
            <div className="door-status-card">
              <p className="info-label">Current Status</p>
              <span className={`status-indicator status-${currentDoor.status}`}>
                {currentDoor.status.toUpperCase()}
              </span>
            </div>
            <div className="door-status-card">
              <p className="info-label">Last Changed</p>
              <p className="info-value">
                {new Date(currentDoor.lastStatusChangeAt).toLocaleString()}
              </p>
            </div>
            {currentDoor.lastAccessBy && (
              <div className="door-status-card">
                <p className="info-label">Last Access By</p>
                <p className="info-value">{currentDoor.lastAccessBy}</p>
              </div>
            )}
          </div>
        )}
      </div>

      <div className="action-summary">
        <h2>Access Summary</h2>
        <div className="summary-cards">
          <div className="summary-card opened">
            <p className="summary-label">Opened</p>
            <p className="summary-count">{actionCounts.opened}</p>
          </div>
          <div className="summary-card closed">
            <p className="summary-label">Closed</p>
            <p className="summary-count">{actionCounts.closed}</p>
          </div>
          <div className="summary-card locked">
            <p className="summary-label">Locked</p>
            <p className="summary-count">{actionCounts.locked}</p>
          </div>
          <div className="summary-card unlocked">
            <p className="summary-label">Unlocked</p>
            <p className="summary-count">{actionCounts.unlocked}</p>
          </div>
        </div>
      </div>

      <div className="audit-log-table-container">
        <h2>Access Log</h2>
        {logsLoading ? (
          <div className="loading-small">Loading audit log...</div>
        ) : logs.length > 0 ? (
          <>
            <table className="audit-log-table">
              <thead>
                <tr>
                  <th>Timestamp</th>
                  <th>Action</th>
                  <th>Accessed By</th>
                </tr>
              </thead>
              <tbody>
                {logs.map((log) => (
                  <tr key={log.id} className={`log-row log-${log.action}`}>
                    <td>{new Date(log.accessAt).toLocaleString()}</td>
                    <td>
                      <span className={`action-tag action-${log.action}`}>
                        {log.action.toUpperCase()}
                      </span>
                    </td>
                    <td>{log.accessBy}</td>
                  </tr>
                ))}
              </tbody>
            </table>

            <div className="pagination">
              <button
                className="page-btn"
                onClick={() => setPageNumber(Math.max(1, pageNumber - 1))}
                disabled={pageNumber === 1}
              >
                Previous
              </button>
              <span className="page-info">Page {pageNumber}</span>
              <button
                className="page-btn"
                onClick={() => setPageNumber(pageNumber + 1)}
                disabled={logs.length < 50}
              >
                Next
              </button>
            </div>
          </>
        ) : (
          <div className="no-logs">No access logs found</div>
        )}
      </div>
    </div>
  )
}
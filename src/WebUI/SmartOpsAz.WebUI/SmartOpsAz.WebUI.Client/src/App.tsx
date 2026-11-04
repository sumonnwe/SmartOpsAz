import { BrowserRouter as Router, Routes, Route, Link } from 'react-router-dom'
import { OperationalDashboard } from './pages/OperationalDashboard'
import { AlertManagement } from './pages/AlertManagement'
import { TemperatureMonitoring } from './pages/TemperatureMonitoring'
import { DoorAuditLog } from './pages/DoorAuditLog'
import './App.css'

function App() {
  return (
    <Router>
      <div className="app">
        <nav className="navbar">
          <div className="navbar-brand">
            <h2>SmartOps</h2>
          </div>
          <ul className="navbar-menu">
            <li>
              <Link to="/">Dashboard</Link>
            </li>
            <li>
              <Link to="/alerts">Alerts</Link>
            </li>
            <li>
              <Link to="/temperature">Temperature</Link>
            </li>
            <li>
              <Link to="/doors">Door Access</Link>
            </li>
          </ul>
        </nav>

        <main className="main-content">
          <Routes>
            <Route path="/" element={<OperationalDashboard />} />
            <Route path="/alerts" element={<AlertManagement />} />
            <Route path="/temperature" element={<TemperatureMonitoring />} />
            <Route path="/doors" element={<DoorAuditLog />} />
          </Routes>
        </main>
      </div>
    </Router>
  )
}

export default App

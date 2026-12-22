/**
 * Toast Notification System Setup Guide
 * 
 * To use toast notifications in your app, follow these steps:
 * 
 * 1. In your main App.tsx or layout component, wrap your routes with ToastProvider:
 * 
 *    import { ToastProvider } from './features/dashboard/contexts/ToastContext'
 *    import { DashboardPage } from './features/dashboard/pages/DashboardPage'
 * 
 *    export function App() {
 *      return (
 *        <ToastProvider>
 *          <Router>
 *            <Routes>
 *              <Route path="/dashboard" element={<DashboardPage />} />
 *              {/* other routes */}
 *            </Routes>
 *          </Router>
 *        </ToastProvider>
 *      )
 *    }
 * 
 * 2. In any component within the ToastProvider, use the useToast hook:
 * 
 *    import { useToast } from './features/dashboard/contexts/ToastContext'
 * 
 *    export function MyComponent() {
 *      const { addToast } = useToast()
 * 
 *      const handleAction = async () => {
 *        try {
 *          // do something
 *          addToast({
 *            type: 'success',
 *            title: 'Success!',
 *            message: 'Action completed successfully',
 *            duration: 5000
 *          })
 *        } catch (error) {
 *          addToast({
 *            type: 'error',
 *            title: 'Error',
 *            message: error.message,
 *            duration: 6000
 *          })
 *        }
 *      }
 * 
 *      return <button onClick={handleAction}>Do Something</button>
 *    }
 * 
 * Toast Types:
 * - 'success' (green)
 * - 'error' (red)
 * - 'warning' (orange)
 * - 'info' (blue)
 * 
 * Duration is in milliseconds. Set to 0 or negative for no auto-dismiss.
 */

export const TOAST_SETUP_COMPLETE = true

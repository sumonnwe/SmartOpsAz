# Inventory Management UI Implementation

## Overview

The Inventory Management feature in the WebUI provides a complete user interface for managing medical equipment assets. The implementation includes pages for listing, creating, editing, and managing inventory items with real-time interaction with the InventoryService.

## Architecture

### Directory Structure

```
src/WebUI/SmartOpsAz.WebUI/smartopsaz.webui.client/src/features/inventory/
??? pages/
?   ??? InventoryListPage.tsx      # List and search inventory
?   ??? InventoryRegisterPage.tsx  # Register new asset
?   ??? InventoryDetailPage.tsx    # View asset details
?   ??? InventoryEditPage.tsx      # Edit asset information
??? (future: components/, hooks/, etc.)
```

### Service Layer

Located at: `src/WebUI/SmartOpsAz.WebUI/smartopsaz.webui.client/src/services/inventoryService.ts`

**Responsibilities**:
- Communicate with InventoryService API
- Handle authentication and authorization
- Transform responses to UI types
- Provide error handling

## Implemented Pages

### 1. InventoryListPage

**Route**: `/inventory`  
**Components**: Main inventory management interface  
**Features**:
- Paginated table of all inventory items
- Real-time search by asset tag, name, or serial number
- Filter by: Status, Department, Location, Device Type
- Sort by columns
- Actions menu per item: View, Edit, Delete (Retire)
- Refresh button for manual updates
- Role-based access control (BiomedicalEngineer-only retire)

**Key State**:
```typescript
- inventoryItems: InventoryItem[] // Current page items
- page: number                      // Current page (0-indexed)
- rowsPerPage: number              // Items per page
- totalCount: number               // Total matching items
- searchText: string               // Search query
- filterStatus: InventoryStatus    // Status filter
- filterDepartment: string         // Department filter
- filterLocation: string           // Location filter
- isLoading: boolean               // Loading state
- error: string | null             // Error message
```

**API Calls**:
- `GET /api/inventory` with query parameters for search/filter
- Response: `{ items: InventoryItem[], totalCount: number }`

### 2. InventoryRegisterPage

**Route**: `/inventory/register`  
**Components**: Form to register new inventory assets  
**Features**:
- Form validation with real-time error display
- Fields: Asset Tag, Device Name, Serial Number, Device Type, Manufacturer, Model Number, Purchase Date, Warranty Expiration, Department, Location
- Required fields: Asset Tag, Device Name, Serial Number, Device Type, Manufacturer
- Success notification and automatic redirect on completion
- Error handling with user-friendly messages
- Handles 409 Conflict (duplicate asset tag/serial)

**Form Validation**:
- Asset Tag: Required, unique
- Serial Number: Required, unique
- Device Name: Required, 2-150 chars
- Device Type: Required
- Manufacturer: Required

**API Calls**:
- `POST /api/inventory` with RegisterInventoryRequest
- Response: `RegisterInventoryResponse { inventoryId: Guid, assetTag: string, serialNumber: string }`

### 3. InventoryDetailPage

**Route**: `/inventory/:id`  
**Components**: Display asset details  
**Features**:
- Read-only view of asset properties
- Asset status badge with color coding
- Movement/transfer history timeline
- Related IoT device information (if linked)
- Last updated timestamp
- Navigation to edit page
- Back button

### 4. InventoryEditPage

**Route**: `/inventory/:id/edit`  
**Components**: Edit asset information  
**Features**:
- Edit: Device Name, Device Type, Department, Location
- Immutable fields: Asset Tag, Serial Number (original registration)
- Form validation
- Save and Cancel buttons
- Confirmation on changes
- Error handling

## Type Definitions

Located at: `src/WebUI/SmartOpsAz.WebUI/smartopsaz.webui.client/src/types/api.types.ts`

### InventoryItem
```typescript
export interface InventoryItem {
  inventoryId: Guid;
  assetTag: string;              // Unique identifier
  serialNumber: string;           // Unique serial
  deviceName: string;
  deviceType?: string;
  manufacturer?: string;
  modelNumber?: string;
  department?: string;            // Assigned department
  location?: string;              // Current location
  purchaseDate?: string;          // ISO format
  warrantyExpiration?: string;    // ISO format
  status: InventoryStatus;        // See enum below
  createdAt: string;              // ISO format
  updatedAt: string;              // ISO format
}
```

### InventoryStatus Enum
```typescript
export enum InventoryStatus {
  Available = 0,     // Ready for use
  InUse = 1,        // Assigned and in use
  Maintenance = 2,   // In maintenance/repair
  Offline = 3,       // Not responsive
  Retired = 4        // Removed from inventory
}
```

### InventoryStatusLabel
```typescript
export const InventoryStatusLabel: Record<InventoryStatus, string> = {
  [InventoryStatus.Available]: 'Available',
  [InventoryStatus.InUse]: 'In Use',
  [InventoryStatus.Maintenance]: 'Maintenance',
  [InventoryStatus.Offline]: 'Offline',
  [InventoryStatus.Retired]: 'Retired'
};
```

### InventoryStatusColor
```typescript
export const InventoryStatusColor: Record<InventoryStatus, string> = {
  [InventoryStatus.Available]: '#10b981',   // Green
  [InventoryStatus.InUse]: '#3b82f6',       // Blue
  [InventoryStatus.Maintenance]: '#f59e0b', // Amber
  [InventoryStatus.Offline]: '#ef4444',     // Red
  [InventoryStatus.Retired]: '#6b7280'      // Gray
};
```

### SearchInventoryRequest
```typescript
export interface SearchInventoryRequest {
  search?: string;      // Full-text search
  status?: InventoryStatus;
  department?: string;
  location?: string;
  deviceType?: string;
  page: number;         // 1-indexed (backend)
  pageSize: number;     // Items per page
}
```

### RegisterInventoryRequest
```typescript
export interface RegisterInventoryRequest {
  assetTag: string;
  deviceName: string;
  serialNumber: string;
  deviceType: string;
  manufacturer?: string;
  modelNumber?: string;
  purchaseDate?: string;        // ISO format
  warrantyExpiration?: string;  // ISO format
  department?: string;
  location?: string;
}
```

### RegisterInventoryResponse
```typescript
export interface RegisterInventoryResponse {
  inventoryId: Guid;
  assetTag: string;
  serialNumber: string;
}
```

## Service Implementation

### InventoryService Methods

```typescript
export const inventoryService = {
  // Search with filters and pagination
  async search(params: SearchInventoryRequest): Promise<SearchInventoryResponse>

  // Get single item by ID
  async getById(id: Guid): Promise<InventoryItem | null>

  // Register new asset
  async register(request: RegisterInventoryRequest): Promise<RegisterInventoryResponse>

  // Update asset details
  async update(id: Guid, request: UpdateInventoryRequest): Promise<void>

  // Assign to department
  async assignDepartment(id: Guid, department: string): Promise<void>

  // Transfer to new location
  async transfer(id: Guid, location: string): Promise<void>

  // Retire asset (BiomedicalEngineer only)
  async retire(id: Guid): Promise<void>

  // Get asset movement history
  async getHistory(id: Guid): Promise<AssetHistoryDto[]>

  // Map DTO to UI type
  mapInventoryItem(item: unknown): InventoryItem
};
```

## Error Handling

### HTTP Status Codes Handled

| Status | Scenario | User Message |
|--------|----------|--------------|
| 400 | Invalid input | "Invalid input. Please check your entries." |
| 401 | Session expired | "Your session has expired. Please log in again." |
| 403 | Insufficient permissions | "You do not have permission to [action]." |
| 404 | Item not found | "[Item] not found." |
| 409 | Duplicate asset tag/serial | "This Asset Tag or Serial Number already exists." |
| 5xx | Server error | "Failed to [action]. Please try again." |

## UI Components Used

All components from Material-UI (`@mui/material`):
- `Box` - Layout container
- `Button` - Interactive buttons
- `Card`, `CardContent` - Card containers
- `TextField` - Text input and select dropdowns
- `Table`, `TableHead`, `TableRow`, `TableCell`, `TableBody`, `TableContainer` - Data table
- `TablePagination` - Pagination controls
- `Chip` - Status badges
- `IconButton` - Icon-only buttons
- `Menu`, `MenuItem` - Action menus
- `Dialog`, `DialogTitle`, `DialogContent`, `DialogActions` - Modals
- `Alert` - Error/success messages
- `CircularProgress` - Loading spinner
- `Grid` - Responsive grid layout
- `Typography` - Text elements

## Responsive Design

- **Mobile (xs < 600px)**: Single column layout, stacked inputs
- **Tablet (sm 600-960px)**: 2-column grid
- **Desktop (md 960-1280px)**: 3-4 column grid
- **Large Desktop (lg > 1280px)**: Full width with optimal spacing

## Performance Optimizations

1. **Pagination**: Default 10 items/page, reduces data transfer
2. **Debounced Search**: Prevents excessive API calls while typing
3. **Lazy Loading**: Pages loaded on-demand via React Router
4. **Memoization**: Components wrapped with React.memo where appropriate
5. **Conditional Rendering**: Only render visible table rows

## Authentication & Authorization

### Required Roles

- **View/Search**: Any authenticated user
- **Register Asset**: `BiomedicalEngineer`, `HospitalAdministrator`
- **Update Asset**: `BiomedicalEngineer`, `HospitalAdministrator`
- **Assign Department**: `BiomedicalEngineer`, `HospitalAdministrator`
- **Transfer Location**: `BiomedicalEngineer`, `HospitalAdministrator`
- **Retire Asset**: `BiomedicalEngineer`, `HospitalAdministrator`

### Implementation

```typescript
const { user } = useAuth()
const canRetire = user?.role === 'BiomedicalEngineer' || 
                  user?.role === 'HospitalAdministrator'
```

## API Integration Points

### Service Base URL

- **Development**: `/inventory-api` (proxied to http://localhost:5102)
- **Production**: `VITE_INVENTORY_API_URL` environment variable

### Request/Response Flow

```
React Component
  ?
inventoryService.methodName()
  ?
apiClient.get/post/put/delete()
  ?
HTTP Request to InventoryService API
  ?
InventoryController
  ?
Application Handler (MediatR)
  ?
Business Logic + Database
  ?
HTTP Response with DTO
  ?
mapInventoryItem() Transform
  ?
React State Update
  ?
Re-render Component
```

## Testing Strategy

### Unit Tests (Future)
- Service method mocking
- Component rendering
- Form validation
- Error state handling

### Integration Tests (Future)
- Full workflow: Search ? Register ? Update ? Transfer ? Retire
- Role-based access control verification
- Error scenarios

### Manual Testing Checklist

- [ ] Search with various filters
- [ ] Register new asset with all variations
- [ ] Edit asset information
- [ ] Assign to department
- [ ] Transfer location
- [ ] Retire asset (BiomedicalEngineer only)
- [ ] Verify error messages
- [ ] Test on mobile/tablet/desktop
- [ ] Verify loading states
- [ ] Pagination navigation

## Future Enhancements

1. **Bulk Operations**: Select multiple items for batch operations
2. **Export to CSV**: Download inventory list
3. **Import/Barcode Scanner**: Quick registration via scanner
4. **Advanced Filters**: Date range, asset condition, cost range
5. **Asset Linking**: Link to IoT devices and sensors
6. **Real-time Updates**: WebSocket integration for live data
7. **Audit Trail**: View all changes to each asset
8. **Custom Fields**: Configurable attributes per asset type
9. **Maintenance Scheduling**: Track and schedule maintenance
10. **Image/Attachment Support**: Upload photos and documents

## Known Limitations

1. **Immutable Serial Number**: Cannot change after initial registration (by design)
2. **No Bulk Operations**: Currently single-item operations only
3. **No Real-time Sync**: Manual refresh required for external changes
4. **Limited History**: Movement history may have retention limits

## References

- **Inventory Service API**: `src/InventoryService/InventoryService.Api/Controllers/InventoryController.cs`
- **Domain Model**: `src/InventoryService/InventoryService.Domain/Entities/InventoryItem.cs`
- **Event Publishing**: `src/InventoryService/EVENT_PUBLISHING_IMPLEMENTATION.md`
- **Requirements**: `docs/Smart_Inventory_Device_Monitoring_Developer_Requirements.md` (Section 7.1-7.2)

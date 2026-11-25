# SignalR Real-Time Communication Implementation

## Overview
This implementation adds real-time communication support to the ProjectFramework using SignalR. The feature allows real-time messaging, settings updates, and echo functionality between the web server and mobile app clients.

## Components

### 1. SignalR Hub (ProjectFramework.Web)
- **File**: `Hubs/ProjectFrameworkHub.cs`
- **Endpoint**: `/projectframeworkhub`
- **Features**:
  - User group management
  - Message broadcasting
  - Echo message functionality
  - Settings update notifications
  - Status updates
  - Real-time message logging

### 2. SignalR Client Service (ProjectFramework.App)
- **File**: `Services/SignalRService.cs`
- **Features**:
  - Connection management
  - Event handling
  - Message sending/receiving
  - Automatic reconnection
  - IAppEvents implementation

### 3. UI Integration (ProjectFramework.App)
- **File**: `Views/MainPage.xaml` and `Views/MainPage.xaml.cs`
- **Features**:
  - Real-time communication controls
  - Connection status display
  - Message logs with copy/clear functionality
  - Echo message testing
  - Settings update notifications

## Configuration

### Web Server (ProjectFramework.Web)
1. SignalR is configured in `Startup.cs`
2. Hub is mapped to `/projectframeworkhub`
3. CORS is enabled for cross-origin requests
4. Settings controller sends real-time updates when settings are modified

### Mobile App (ProjectFramework.App)
1. SignalR client package is referenced
2. Real-time communication is enabled based on `AuthInfo.EnableRealTimeComm`
3. Controls are shown/hidden based on real-time communication availability

## Usage

### Enabling Real-Time Communication
1. Set `EnableRealTimeCommunication` to `true` in the database settings
2. User must be authenticated with valid credentials
3. Real-time communication controls will appear in the main page

### Features Available

#### 1. Connection Management
- **Connect**: Establishes connection to SignalR hub
- **Disconnect**: Closes connection to SignalR hub
- **Auto-connect**: Automatically connects on app startup if enabled

#### 2. Echo Messages
- Send echo messages to test real-time communication
- Server echoes back the message to all connected clients
- Messages appear in the real-time message log

#### 3. Settings Updates
- When settings are updated from the web interface, all connected clients receive notifications
- When settings are updated from the mobile app, other connected clients receive notifications
- Settings are automatically refreshed when updates are received

#### 4. Message Logging
- All real-time messages are logged with timestamps
- **Copy**: Copies all logged messages to clipboard
- **Clear**: Clears the message log

#### 5. Status Updates
- Connection status is displayed in real-time
- User join/leave notifications
- Error messages and debugging information

## API Endpoints

### Settings Controller
- `POST /api/settings/UpdateSettingsInfo` - Updates settings and sends real-time notification
- `GET /api/settings/GetRealTimeCommunication` - Gets real-time communication status
- `POST /api/settings/TestEcho` - Sends echo message to all connected clients

### Authentication
- `GET /api/auth/ValidateUser` - Returns `AuthInfo` with `EnableRealTimeComm` flag

## Database Configuration
The real-time communication feature is controlled by the `EnableRealTimeCommunication` setting in the database. This setting is checked during user authentication and determines whether real-time features are available.

## Error Handling
- Connection failures are handled gracefully with retry logic
- Error messages are displayed in the message log
- Fallback to local settings if real-time communication fails
- Automatic reconnection on connection loss

## Testing
1. Start the web server
2. Run the mobile app
3. Login with valid credentials
4. If real-time communication is enabled, the controls will appear
5. Click "Connect" to establish connection
6. Send echo messages to test functionality
7. Update settings to see real-time notifications

## Troubleshooting
- Check that SignalR package is properly installed
- Verify CORS configuration allows the mobile app domain
- Ensure database has `EnableRealTimeCommunication` setting
- Check console logs for connection errors
- Verify network connectivity between app and server

# EventEase - Quick Start Guide

## 5-Minute Setup

### 1. Prerequisites Check
```bash
# Verify .NET 10.0 is installed
dotnet --version
```
Should show version 10.x.x or higher

### 2. Build & Run
```bash
cd c:\Users\rstertz\source\VSCode\Coursera\EventEase

# Restore packages
dotnet restore

# Build project
dotnet build

# Run development server
dotnet run
```

### 3. Access Application
Open browser to: `https://localhost:5001`

---

## Core User Workflows

### Scenario 1: Browse Events
1. Navigate to `/events` or click "Events" in menu
2. See list of available events
3. Click on event card for details
4. View event information and attendance

### Scenario 2: Register for Event
1. From event details, click "Register" button
2. Fill in form fields:
   - Full Name (required, 2-100 chars)
   - Email (required, valid format)
   - Phone (required, valid format)
   - Accept Terms (required checkbox)
3. Click "Register"
4. See success message
5. Auto-redirected to event page
6. Session shows "Logged in as: [Your Name]"

### Scenario 3: View Session Status
1. Look at left navigation sidebar
2. See user session block at top
3. Shows username if logged in
4. Click "Log Out" to clear session

### Scenario 4: Track Attendance
1. Go to any event details page
2. Scroll to "Attendance Statistics"
3. View:
   - Total Registrations
   - Attendance Confirmed
   - Attendance Rate %
   - List of attendees with status

---

## Form Validation Rules

### Name Field
- ✅ Required
- ✅ Minimum 2 characters
- ✅ Maximum 100 characters
- ✗ Cannot be empty
- ✗ Cannot be just spaces

### Email Field
- ✅ Required
- ✅ Valid email format (user@domain.com)
- ✗ Cannot be empty
- ✗ Invalid format shows error

### Phone Field
- ✅ Required
- ✅ Valid phone format
- ✗ Cannot be empty
- ✗ Invalid format shows error

### Terms Checkbox
- ✅ Must be checked
- ✗ Form won't submit if unchecked

---

## Component Overview

### EventCard Component
- Display: Event name, date, location
- Links: "View Details" button
- Validation: Shows error for invalid data
- Performance: Optimized with @key directive

### RegisterForm Component
- Validation: Real-time feedback
- Error messages: Descriptive and helpful
- Submission: Only valid data accepted
- Confirmation: Success message displayed

### UserSessionDisplay Component
- Location: Navigation menu
- Shows: Current user name
- Action: Quick logout button

### AttendanceDisplay Component
- Location: Event details page
- Shows: Statistics and attendee list
- Updates: Real-time as registrations occur

---

## Service Architecture

### UserSession Service
```
Tracks: Currently logged-in user
Stores: Name, Email, Registered Event IDs
Methods:
  - RegisterForEvent(eventId)
  - IsRegisteredForEvent(eventId)
  - ClearSession()
Events:
  - OnSessionChanged (fires when session updates)
```

### AttendanceTracker Service
```
Tracks: Event registrations and attendance
Stores: Attendance records with timestamps
Methods:
  - RegisterAttendance(eventId, email)
  - MarkAsAttended(eventId, email)
  - GetEventAttendees(eventId)
  - GetUserAttendance(email)
  - GetAttendanceCount(eventId)
  - GetRegistrationCount(eventId)
```

---

## Common Tasks

### Register Multiple Events
1. Register for event 1
2. Go back to `/events`
3. Find different event
4. Click register again
5. UserSession tracks all registrations

### Check Your Registrations
1. Session maintains list of registered event IDs
2. Access via: `UserSession.RegisteredEventIds`
3. Shows all events you're registered for

### Logout
1. Click "Log Out" in navigation sidebar
2. Session cleared
3. All user data removed
4. Can register as different user

### View Event Attendance
1. Go to event details page
2. Scroll to "Attendance Statistics"
3. View:
   - Total who registered
   - Confirmed attendance
   - Attendance percentage
   - Individual attendees

---

## Navigation Map

```
Home (/)
├── Events (/events)
│   ├── Event Details (/events/1, /events/2, etc)
│   │   └── Register (/register/1, /register/2, etc)
│   └── Register via direct link (/register/1)
└── Other Pages (Counter, Weather Demo)
```

---

## Error Messages & Solutions

### "Event not found"
**Cause**: Trying to view event that doesn't exist
**Solution**: Back to events list, choose valid event

### "Invalid event data"
**Cause**: Component received null or empty event
**Solution**: Refresh page or navigate back

### "Please correct the errors below"
**Cause**: Form has invalid fields
**Solution**: Check error messages, fix fields, resubmit

### "Name is required"
**Cause**: Name field empty
**Solution**: Enter your full name (2-100 chars)

### "Invalid email format"
**Cause**: Email doesn't match pattern
**Solution**: Use format: user@domain.com

### "Invalid phone number"
**Cause**: Phone doesn't match pattern
**Solution**: Use format: xxx-xxxxxxx or similar

### "Please accept the terms and conditions"
**Cause**: Checkbox not checked
**Solution**: Check the terms checkbox

---

## Development Commands

### Run with Different Port
```bash
dotnet run --urls "https://localhost:5002"
```

### Build for Release
```bash
dotnet publish -c Release
```

### Clean Build
```bash
dotnet clean
dotnet restore
dotnet build
```

### Run Tests (when added)
```bash
dotnet test
```

---

## Keyboard Shortcuts

| Action | Shortcut |
|--------|----------|
| Hard refresh | Ctrl+Shift+R or Cmd+Shift+R |
| Developer tools | F12 |
| Clear cache | Ctrl+Shift+Delete |
| Focus address bar | Ctrl+L or Cmd+L |

---

## Browser Compatibility

| Browser | Version | Status |
|---------|---------|--------|
| Chrome | Latest | ✅ Fully Supported |
| Firefox | Latest | ✅ Fully Supported |
| Safari | Latest | ✅ Fully Supported |
| Edge | Latest | ✅ Fully Supported |
| IE 11 | - | ❌ Not Supported |

---

## Performance Tips

1. **Refresh Page**: Clear browser cache if UI seems stale
2. **Check Console**: Press F12 to see any JavaScript errors
3. **Reload App**: Restart `dotnet run` if experiencing issues
4. **Clear State**: Log out to reset session completely

---

## Feature Checklist

- ✅ Event Browsing
- ✅ Event Details View
- ✅ User Registration
- ✅ Form Validation
- ✅ Session Management
- ✅ Attendance Tracking
- ✅ Statistics Dashboard
- ✅ Error Handling
- ✅ Navigation
- ✅ Responsive Design

---

## What's Next?

See full documentation in:
- [README.md](README.md) - Complete project overview
- [TESTING_AND_OPTIMIZATION.md](TESTING_AND_OPTIMIZATION.md) - Test procedures
- [COPILOT_ASSISTANCE_REPORT.md](COPILOT_ASSISTANCE_REPORT.md) - Development insights

---

## Support

### Common Issues

**Port Already in Use**:
```bash
dotnet run --urls "https://localhost:5002"
```

**Hot Reload Not Working**:
1. Stop the server
2. Clear browser cache (Ctrl+Shift+Delete)
3. Restart server
4. Refresh page

**Form Not Submitting**:
1. Check browser console (F12)
2. Verify all errors are resolved
3. Ensure checkbox is checked

**Session Lost**:
- Session is in-memory only
- Persists until logout or server restart
- Data lost on server crash (normal for dev)

---

## Ready to Go! 🚀

Your EventEase application is ready to use. Start registering for events and tracking attendance!

---

**Created**: March 26, 2026  
**Version**: 1.0 Production Ready  
**Framework**: .NET 10.0 Blazor WebAssembly

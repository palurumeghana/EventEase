# EventEase

EventEase is a Blazor WebAssembly application for managing events, user registrations, and attendance tracking. Users can log in, view events, register for them, and mark themselves as checked-in.  

---

## Features

- User login with session management (Blazored.LocalStorage)
- Event listing and event detail view
- Registration for events with seat validation
- Attendance tracking with check-in functionality
- Dynamic updates for check-in without page reload
- Logout support and session persistence across pages

---

## Project Structure & Code Overview

### 1. **Program.cs**
- Configures Blazor WebAssembly host.
- Registers services:
  - `EventService` – handles events, registrations, and attendance.
  - `SessionService` – handles user session storage.
- Registers `Blazored.LocalStorage`.
- Adds root components (`App`, `HeadOutlet`).

---

### 2. **Services**

#### a) `SessionService.cs`
- Handles login session using local storage:
  - `SetUser(userName)` – store username.
  - `GetUser()` – retrieve username.
  - `Logout()` – remove username.

#### b) `EventService.cs`
- Manages events, registrations, and attendance:
  - `GetEventsAsync()` / `GetEventAsync(id)` – fetch all events or single event.
  - `RegisterAsync(RegistrationModel)` – add a registration.
  - `GetAllRegistrationsAsync()` / `GetRegistrationsForEventAsync(eventId)` – fetch registrations.
  - `MarkAttendanceAsync(eventId, userName)` – mark user as checked-in.
  - `GetAttendanceForEventAsync(eventId)` – get attendance list.

---

### 3. **Models**

#### a) `EventModel.cs`
- Represents an event:
  - `Id`, `Name`, `Date`, `Location`.

#### b) `RegistrationModel.cs`
- Represents a user registration:
  - `Name`, `Email`, `NumberOfSeats`, `EventId`, `UserName`.

#### c) `AttendanceModel.cs`
- Represents event attendance:
  - `EventId`, `UserName`, `CheckInTime`.

---

### 4. **Pages & Components**

#### a) **Login.razor**
- Allows users to enter a username and log in.
- Saves session in local storage.
- Redirects to main page after login.

#### b) **Register.razor**
- Event registration page for a specific `EventId`.
- Uses `EditForm` with validation for:
  - Name (required, max 100 characters)
  - Email (required, valid format)
  - Number of seats (1–10)
- Saves registration with logged-in username.

#### c) **Registrations.razor**
- Shows all registrations for the logged-in user.
- Displays a table with event, name, email, seats, and attendance status.
- Allows check-in with a button that updates dynamically.
- Prevents duplicate check-ins.

#### d) **EventList.razor**
- Lists all available events.
- Clicking on an event navigates to `EventDetails` for more info and registration.

#### e) **EventDetails.razor**
- Shows detailed info for a specific event:
  - Name, date, location
  - Registration form
  - Displays registration success message after submission

#### f) **MainLayout.razor**
- Layout for the app:
  - Sidebar with navigation (`NavMenu`)
  - Top row for links
  - Shows logged-in user info
  - Logout button always visible without page refresh

---

### 5. **Session Management**
- Login required to access registration pages.
- Username stored in browser local storage.
- Logout clears session and redirects to login.

---

### 6. **Attendance Tracking**
- Users can mark attendance ("Check-In") for events.
- Status updates immediately in the UI.
- Duplicate check-ins are prevented.

---

### 7. **Development Notes**
- Blazored.LocalStorage used for persistence.
- Services are scoped to allow dependency injection in components.
- Copilot assisted in:
  - Creating services for events, registrations, and attendance
  - Building pages with forms, validation, and session checks
  - Implementing check-in functionality
- Hot reload used during development for faster iteration.

---

### 8. **How the App Works**
1. User logs in via `Login.razor`.
2. User sees a list of events on `EventList.razor`.
3. Clicking an event navigates to `EventDetails.razor`.
4. User registers for the event via `Register.razor`.
5. User can view their registrations and check-in via `Registrations.razor`.
6. Attendance updates dynamically without needing to refresh.
7. Logout clears the session and redirects back to login.

---

### 9. **Technologies**
- Blazor WebAssembly
- .NET 8 (or latest)
- Blazored.LocalStorage for session storage
- C# for backend logic in WebAssembly
- HTML/CSS for layout and styling

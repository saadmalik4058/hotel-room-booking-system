# Hotel Room Booking System

A desktop **Hotel Room Booking System** built with **C# / Windows Forms (.NET 8)** and
**ADO.NET** over a **SQLite** database. It manages rooms, guests and bookings with full
CRUD, input validation, a dashboard with charts, search/filter, and more.

> Course project for **Advanced Programming (COSC-5136)**.

---

## Features

- **Rooms** – add / edit / delete rooms (number, type, price, capacity, status)
- **Guests** – add / edit / delete guests (name, phone, email, ID number)
- **Bookings** – create reservations linking a guest to a room for a date range,
  with an automatically calculated total and **double-booking prevention**
- **Dashboard** – summary cards + 3 charts (bookings by room type, revenue by month,
  rooms by status), all drawn with GDI+ (no external chart library)
- **Search & filter**, **column sorting** (click a column header), a **status bar**
  (logged-in user, record count, last action), an **async** list load with a
  **loading indicator**

## Project structure

```
HotelRoomBookingSystem/
├── HotelRoomBookingSystem.sln
└── HotelRoomBookingSystem/
    ├── Program.cs                 ← entry point; initializes the database
    ├── AppSession.cs              ← current user (for the status bar)
    ├── App.config                 ← connection string lives here
    ├── Models/                    ← Room, Guest, Booking (+ BookingView)
    ├── Data/                      ← ADO.NET data access layer
    │   ├── DatabaseHelper.cs      ← connection + schema creation + seed data
    │   ├── RoomRepository.cs
    │   ├── GuestRepository.cs
    │   ├── BookingRepository.cs   ← includes an async method
    │   └── StatsRepository.cs     ← aggregate queries for the charts
    ├── Controls/
    │   └── SimpleChart.cs         ← reusable GDI+ bar/pie chart
    └── Forms/
        ├── MainForm.cs            ← sidebar navigation + status bar
        └── Sections/
            ├── DashboardControl.cs
            ├── RoomsControl.cs    + RoomEditForm.cs
            ├── GuestsControl.cs   + GuestEditForm.cs
            └── BookingsControl.cs + BookingEditForm.cs
```

The app is layered: **UI (Forms)** → **Data Access Layer (Data)** → **Database**.
Forms never write SQL directly; they call repository methods. The connection string
lives in exactly one place (`App.config`, read by `DatabaseHelper`).

## How to run

1. Install **Visual Studio 2022 Community** (free) and tick the
   **".NET desktop development"** workload during installation.
2. Open `HotelRoomBookingSystem.sln`.
3. Press **F5** (or the green Run button).

On first run the app **creates `hotel.db` automatically** next to the executable and
fills it with a few sample rooms, guests and bookings — so there is **no database to
install or configure**. Delete `hotel.db` if you ever want a fresh start.

> Requires the **.NET 8 SDK**, which Visual Studio 2022 installs with the desktop
> workload. The two NuGet packages (`Microsoft.Data.Sqlite`,
> `System.Configuration.ConfigurationManager`) restore automatically on the first build.

## Database schema

- **Rooms**(Id, RoomNumber, RoomType, PricePerNight, Capacity, Status)
- **Guests**(Id, FullName, Phone, Email, IdNumber)
- **Bookings**(Id, RoomId→Rooms, GuestId→Guests, CheckIn, CheckOut, TotalAmount, Status, CreatedAt)

## How it maps to the rubric

| # | Criterion | Where it lives |
|---|-----------|----------------|
| 1 | Project Setup & Architecture | Layered folders: Models / Data / Forms / Controls |
| 2 | Database & Connection | `App.config` + `Data/DatabaseHelper.cs` (auto-create + seed) |
| 3 | Data Access Layer (ADO.NET) | `Data/*Repository.cs` — parameterized commands, `using` blocks |
| 4 | UI (Navigation & CRUD) | `MainForm` sidebar + the four section controls + edit dialogs |
| 5 | Validation & UX | Edit forms validate input; bookings block invalid dates & overlaps |
| 6 | Charting Module | `Controls/SimpleChart.cs` + `DashboardControl` (3 charts) |
| 7 | Code Quality & Organization | Consistent naming, comments, one responsibility per file |
| 8 | Demo & Individual Viva | Up to you — see the notes below |

### Bonus features implemented
- Search + dropdown filter (Rooms, Bookings)
- Dashboard combining stats + charts on one page
- Async operation: `BookingRepository.GetAllViewAsync` used by the bookings list
- Status bar (user / record count / last action)
- Column sorting by clicking a DataGridView header
- Loading indicator while the bookings list loads

## Notes for the viva

Be ready to explain, in your own words:
- Why SQL parameters (`$id`) are used instead of building SQL strings (SQL injection).
- The flow when you click **Save** on a booking: validation → `HasOverlap` check →
  repository `Insert/Update` → list reload.
- How `SimpleChart.OnPaint` turns a `Dictionary<string,double>` into bars/pie slices.
- The difference between `GetAllView` (synchronous) and `GetAllViewAsync` (async) and
  why async keeps the window responsive.

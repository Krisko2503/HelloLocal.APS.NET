# Hello Local

**Hello Local** is an ASP.NET Core MVC web application that connects travelers with verified local buddies and guides for authentic city experiences—coffee meetups, hidden spots, photography walks, local food, and nightlife.

---

## Core Features

### Public & Authenticated Users
* **Local Guides Directory:** Browse verified local guides with their city, bio, and hourly rate.
* **Tour Experiences:** Explore curated experiences with search, maximum price filtering, category filtering, and pagination.
* **Bookings:** Authenticated users can create, view, edit, and manage bookings for specific dates.
* **Categories:** Organized browsing of experiences by category.
* **Ratings & Reviews:** Authenticated users can leave ratings (1–5) and comments on experiences and delete their own reviews.

### Administration (`Admin` Role)
* **Dedicated MVC Admin Area (`/Admin/Dashboard`):** Restricted to administrators via `[Area("Admin")]` and `[Authorize(Roles = "Admin")]`.
* **Platform Overview:** Real-time counts for Local Guides, Tour Experiences, Bookings, and Categories with quick management links.
* **Full CRUD & Moderation:** Manage categories, guides, experiences, bookings, and moderate user reviews.

### UI/UX & Error Handling
* **Cohesive Brand Theme:** Unified Bootstrap 5 layout with a custom `#c82a54` brand theme defined in `wwwroot/css/site.css`.
* **Reusable Partial Views:** Modular UI components (`_TourCardPartial`, `_PaginationPartial`, `_LoginPartial`).
* **Custom Error Pages:** Branded `404 Not Found` and `500 Internal Server Error` views.

---

## Architecture & Tech Stack

* **Framework:** ASP.NET Core MVC (.NET)
* **ORM & Database:** Entity Framework Core (Code-First Migrations) with Microsoft SQL Server
* **Authentication & Authorization:** ASP.NET Core Identity with seeded `Admin` and `User` roles
* **Service Layer (Dependency Injection):**
  * `ICategoryService` / `CategoryService`
  * `ILocalGuideService` / `LocalGuideService`
  * `ITourExperienceService` / `TourExperienceService`
  * `IBookingService` / `BookingService`
  * `IReviewService` / `ReviewService`
* **Automated Testing:** xUnit test suite (`HelloLocal.Tests`) using EF Core InMemory database

---

## Database Schema

The application uses 5 core domain entities alongside ASP.NET Core Identity tables:
1. **`LocalGuide`** – Guide profile details (name, city, bio, hourly rate).
2. **`Category`** – Experience categories.
3. **`TourExperience`** – Offerings linked to a `LocalGuide` and `Category`, with a collection of `Review` items.
4. **`Booking`** – Reservations linked to a `TourExperience`.
5. **`Review`** – User ratings and comments linked to a `TourExperience` and `IdentityUser`.

---

## Default Seeded Accounts

On startup, `Program.cs` and `DataSeeder.cs` automatically seed the required roles and default accounts:

| Role  | Email                 | Password    |
|-------|-----------------------|-------------|
| Admin | `admin@hellolocal.bg` | `Admin123!` |
| User  | `user@hellolocal.bg`  | `User123!`  |

---

## Getting Started

### Prerequisites
* .NET SDK (8.0 or later)
* Microsoft SQL Server / SQL Server LocalDB

### Installation & Run
1. **Clone the repository:**
   ```bash
   git clone <repository-url>
   cd HelloLocal

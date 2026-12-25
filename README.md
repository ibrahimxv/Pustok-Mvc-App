# PustokMvcApp

**PustokMvcApp** is an online bookstore web application built with **ASP.NET Core MVC (.NET 10)**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core Identity**. It includes both a customer-facing storefront and a role-protected Admin Panel (`/manage`).

---

## Tech Stack

- **Framework:** .NET 10 (`net10.0`), ASP.NET Core MVC
- **ORM & Database:** Entity Framework Core 10.0.16, SQL Server
- **Authentication & Authorization:** ASP.NET Core Identity (`AppUser`, `IdentityRole`) with separate cookie authentication (`AdminScheme` for `/manage` and default Identity cookie for the storefront)
- **Frontend:** Razor Views, Bootstrap, jQuery Validation (client-side), Slick Slider, SweetAlert2
- **Admin Template:** Majestic Admin (`Areas/Manage`)

---

## Features

### Storefront
- **Home Page:** Dynamic Hero Sliders, Featured Books, New Arrivals, Discounted Books, Deal of the Day, Best Seller Books, and Arts & Photography sections.
- **Book Details & Quick View:** Dynamic book detail page (`/Book/Detail/{id}`) with image gallery, author, tags, stock status, discount calculation, related books, and quick-view modal.
- **Book Reviews & Ratings:** Authenticated users can submit star ratings (1–5) and comments. Average rating is calculated from approved reviews.
- **User Account:** Registration, Login (with Remember Me & lockout support), Logout, and Profile management (`/Account/Profile` for updating details & changing password).
- **Dynamic Layout Settings:** Header/footer contact info and logo loaded dynamically via `LayoutService` from the `Settings` table.

### Admin Panel (`/manage`)
- **Separate Admin Authentication:** Isolated `"AdminScheme"` cookie authentication (`/manage/Account/Login`, `/manage/Account/Logout`).
- **Dashboard:** Live database statistics (Books, Authors, Sliders, Tags, Users, In Stock, Featured, New) and recent listings.
- **Books, Authors & Sliders Management:** Full CRUD operations with image upload/cleanup and modal detail views.
- **Settings Management:** CRUD for key-value site settings, including Logo image upload.
- **User Management:** View users, create users with roles, change roles, block/unblock (`LockoutEnd`), reset passwords, and delete users (via JS/SweetAlert2).
- **Comment Moderation & Notifications:** Approve, reject, or delete book reviews; pending comment notifications in the admin navbar bell and sidebar badge.

---

## Project Structure

```text
PustokMvcApp/
├── Areas/Manage/               # Admin Panel area (/manage)
│   ├── Controllers/            # Dashboard, Account, Book, Author, Slider, Setting, User, Comment
│   ├── Dtos/                   # Admin DTOs (e.g. AdminLoginDto)
│   └── Views/                  # Majestic Admin Razor views & _AdminLayout
├── Controllers/                # Storefront controllers (Home, Account, Book)
├── Data/                       # AppDbContext (IdentityDbContext<AppUser>)
├── Migrations/                 # EF Core migrations
├── Models/                     # Entities (Book, Author, Tag, Slider, Setting, BookComment, AppUser, etc.)
├── Services/                   # LayoutService
├── ViewModels/                 # Storefront & Admin ViewModels
├── Views/                      # Storefront Razor views & _Layout
└── wwwroot/                    # Static assets (css, js, image, manage, uploads)
```

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server / SQL Server Express

### Setup

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd PustokMvcApp
   ```

2. **Configure the database connection**
   Update `DefaultConnection` in `PustokMvcApp/appsettings.json` to match your SQL Server instance.

3. **Apply EF Core migrations**
   ```bash
   dotnet ef database update --project PustokMvcApp
   ```

4. **Run the application**
   ```bash
   dotnet run --project PustokMvcApp
   ```

5. **Access the app**
   - Storefront: `http://localhost:5189`
   - Admin Panel: `http://localhost:5189/manage`


# Give-AID - NGO Website Project

## 🎯 Project Overview
**Give-AID** is a complete, industry-level ASP.NET Core MVC web application for managing NGO operations, donations, and programs. Built with .NET 9.0, Entity Framework Core, SQL Server, and Bootstrap 5.

---

## ✨ Features Implemented

### 👤 User Module
- ✅ User Registration & Login (ASP.NET Core Identity)
- ✅ Browse Donation Causes with Progress Tracking
- ✅ Dummy Payment Gateway with JavaScript Validation
  - Card number (16 digits)
  - Expiry date (MM/YY format)
  - CVV (3 digits)
  - Name on card
- ✅ Donation History & Transaction Tracking
- ✅ Contact Form to Reach Admin
- ✅ View Programs, Partners, and About Pages

### 🔐 Admin Module
- ✅ Secure Admin Dashboard with Statistics
  - Total Users count
  - Total Donations count
  - Total Amount raised
  - Active Causes
- ✅ Manage Donation Causes (CRUD Operations)
- ✅ Manage NGOs
- ✅ Manage Partners
- ✅ View All Donations
- ✅ Manage Contact Queries & Reply
- ✅ View Registered Users

### 🎨 UI/UX Features
- ✅ Modern Gradient Design (Green/Blue Theme)
- ✅ Fully Responsive Bootstrap 5 Layout
- ✅ Animated Progress Bars for Donations
- ✅ Statistics Cards with Icons
- ✅ Hero Section with Call-to-Action
- ✅ Professional Footer with Links
- ✅ Smooth Animations & Hover Effects

---

## 🛠️ Technology Stack

- **Framework**: ASP.NET Core 9.0 MVC
- **Language**: C#
- **ORM**: Entity Framework Core
- **Database**: SQL Server (LocalDB)
- **Authentication**: ASP.NET Core Identity with Roles
- **Frontend**: Bootstrap 5, Custom CSS, Bootstrap Icons
- **Validation**: Data Annotations + JavaScript

---

## 📁 Project Structure

```
GiveAID/
├── Controllers/
│   ├── HomeController.cs          # Home, About, Contact, Partners
│   ├── DonationController.cs      # Donation workflow
│   └── AdminController.cs         # Admin management
├── Models/
│   ├── ApplicationUser.cs         # Extended Identity User
│   ├── DonationCause.cs          # Donation causes
│   ├── Donation.cs               # Donation transactions
│   ├── NGO.cs                    # Partner NGOs
│   ├── Partner.cs                # Corporate partners
│   ├── ContactQuery.cs           # Contact form queries
│   ├── EventProgram.cs           # NGO programs
│   └── GalleryItem.cs            # Image gallery
├── Data/
│   ├── ApplicationDbContext.cs   # EF Core DbContext
│   └── DbInitializer.cs          # Seed data
├── Views/
│   ├── Home/                     # Public pages
│   ├── Donation/                 # Donation views
│   ├── Admin/                    # Admin views
│   └── Shared/
│       └── _Layout.cshtml        # Main layout
└── wwwroot/
    ├── css/site.css              # Custom modern CSS
    └── images/                   # Image assets
```

---

## 🚀 How to Run the Project

### Prerequisites
- Visual Studio 2022 (or VS Code with C# extension)
- .NET 9.0 SDK
- SQL Server / LocalDB

### Step-by-Step Instructions

1. **Open the Project**
   ```bash
   cd "d:\NGO Web\GiveAID"
   code .  # For VS Code
   # OR open GiveAID.sln in Visual Studio 2022
   ```

2. **Restore Dependencies** (automatic on first build)
   ```bash
   dotnet restore
   ```

3. **Build the Project**
   ```bash
   dotnet build
   ```

4. **Run the Application**
   ```bash
   dotnet run
   ```

5. **Access the Website**
   - The app will start on: `https://localhost:5001` or `http://localhost:5000`
   - The database will be created automatically on first run
   - Seed data will be populated

### Default Admin Credentials
```
Email: admin@giveaid.com
Password: Admin@123
```

---

## 📊 Database Schema

The database includes the following tables:
- `AspNetUsers` - Users (extended with profile fields)
- `AspNetRoles` - Roles (Admin, User)
- `DonationCauses` - Donation campaigns
- `Donations` - Transaction records
- `NGOs` - Partner organizations
- `Partners` - Corporate partners
- `ContactQueries` - User inquiries
- `EventPrograms` - NGO programs
- `GalleryItems` - Image gallery

---

## 🎨 Design Highlights

### Color Scheme
- **Primary**: `#28a745` (Green)
- **Secondary**: `#17a2b8` (Blue)
- **Accent**: `#007bff` (Blue)
- **Dark**: `#2c3e50`

### Key UI Components
1. **Gradient Navbar** - Sticky navigation with smooth transitions
2. **Hero Section** - Animated background pattern
3. **Stats Cards** - Color-coded admin statistics
4. **Progress Bars** - Animated donation progress
5. **Card Hover Effects** - Lift and shadow on hover
6. **Form Validation** - Real-time JavaScript validation

---

## 📝 Main Features Walkthrough

### For Users:
1. **Register/Login** - Create account via Identity pages
2. **Browse Causes** - View all donation causes with progress
3. **Make Donation** -
   - Select a cause
   - Enter amount (quick buttons: $10, $25, $50, $100, $500)
   - Fill dummy payment details
   - Get confirmation with transaction ID
4. **View History** - Track all past donations
5. **Contact Admin** - Submit queries via contact form

### For Admins:
1. **Dashboard** - View statistics at a glance
2. **Manage Causes** - Add/Edit/Delete donation causes
3. **View Donations** - See all transactions with totals
4. **Reply to Queries** - Respond to user messages
5. **Manage Content** - Update NGOs, Partners, Programs

---

## 🧪 Testing the Application

### Test Donation Flow:
1. Register a new user
2. Go to "Donate" page
3. Select any cause
4. Enter amount: `100`
5. Card Details (dummy):
   - Card: `1234567890123456`
   - Expiry: `12/25`
   - CVV: `123`
   - Name: `Test User`
6. Submit and verify success page

### Test Admin Features:
1. Login as admin (admin@giveaid.com / Admin@123)
2. Navigate to `/Admin/Dashboard`
3. Create a new cause
4. View donation records
5. Reply to a contact query

---

## 🔧 Configuration

### Connection String
Located in `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GiveAIDDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Seed Data
Automatically populated on first run:
- 1 Admin user
- 5 Donation causes
- 4 Partners
- 2 NGOs
- 3 Event Programs

---

## 📦 Key NuGet Packages

- `Microsoft.AspNetCore.Identity.EntityFrameworkCore` (9.0.9)
- `Microsoft.EntityFrameworkCore.SqlServer` (9.0.9)
- `Microsoft.EntityFrameworkCore.Tools` (9.0.9)
- `Microsoft.AspNetCore.Diagnostics.EntityFrameworkCore` (9.0.9)

---

## 🎯 Project Highlights

✅ **Industry-Level Code** - Clean architecture, separation of concerns
✅ **Secure Authentication** - ASP.NET Core Identity with Roles
✅ **Modern UI** - Bootstrap 5 with custom gradients and animations
✅ **Responsive Design** - Works on desktop, tablet, and mobile
✅ **Database Seeding** - Auto-populated with sample data
✅ **Form Validation** - Both client-side (JavaScript) and server-side
✅ **Transaction Tracking** - Unique transaction IDs for all donations
✅ **Admin Controls** - Complete CRUD operations
✅ **Professional Design** - NGO-themed with soft colors and icons

---

## 🐛 Troubleshooting

**Database Issues:**
```bash
# Reset database
dotnet ef database drop
dotnet run  # Will recreate and seed
```

**Build Errors:**
```bash
dotnet clean
dotnet restore
dotnet build
```

**Port Already in Use:**
- Change port in `Properties/launchSettings.json`
- Or kill existing process

---

## 📧 Contact

For questions or support:
- Email: info@giveaid.org
- Project Location: `d:\NGO Web\GiveAID`

---

## 📄 License

This is a demonstration project for educational purposes.

---

**Built with ❤️ using ASP.NET Core MVC**

# 🏨 FUMiniHotelSystem - Advanced Hotel Management System

## 📋 Overview
FUMiniHotelSystem is a comprehensive Windows Presentation Foundation (WPF) application built with .NET 8, implementing a professional 3-layer architecture with MVVM pattern for hotel management operations. This system demonstrates advanced software engineering principles and modern UI/UX design.

## 🎯 Project Highlights
- **Advanced 3-Layer Architecture** with proper separation of concerns
- **Modern UI/UX Design** with Material Design principles
- **Business Intelligence Dashboard** with real-time analytics
- **Advanced Search & Filtering** across multiple data types
- **Data Export System** supporting multiple formats
- **Professional Code Quality** with interfaces and async patterns

## Features

### 🔐 Authentication System
- **Admin Login**: Default admin account (admin@FUMiniHotelSystem.com / @@abc123@@)
- **Customer Login**: Individual customer accounts
- **Role-based Access**: Different interfaces for Admin and Customer users

### 👥 Customer Management (Admin Only)
- **CRUD Operations**: Create, Read, Update, Delete customers
- **Search Functionality**: Search by name, email, or telephone
- **Data Validation**: Comprehensive input validation
- **Popup Dialogs**: User-friendly forms for data entry

### 🏨 Room Management (Admin Only)
- **Room Types**: Single, Twin, Studio, Deluxe, Suite, President Suite, Connecting Room
- **Room Information**: Room number, description, capacity, pricing
- **Filter by Type**: Filter rooms by room type
- **Search & Filter**: Advanced search capabilities

### 📊 Reporting System (Admin Only)
- **Date Range Reports**: Generate reports for specific periods
- **Booking Statistics**: View booking data with sorting
- **Export Capabilities**: Data export functionality

### 📅 Booking Management
- **Customer Bookings**: Customers can view their booking history
- **New Bookings**: Create new reservations
- **Profile Management**: Customers can update their profiles
- **Real-time Validation**: Booking availability checking

## Technical Architecture

### 🏗️ 3-Layer Architecture
1. **Presentation Layer (WPF)**: User interface and user interactions
2. **Business Layer**: Business logic and services
3. **Data Access Layer**: Repository pattern with in-memory database

### 🎨 MVVM Pattern
- **Models**: Data entities (Customer, Room, RoomType, Booking)
- **Views**: XAML user interfaces
- **ViewModels**: Business logic and data binding

### 🔧 Design Patterns
- **Repository Pattern**: Data access abstraction
- **Singleton Pattern**: Repository instances
- **Command Pattern**: UI command handling

## Project Structure

```
StudentName_ClassCode_A01.sln
├── StudentNameWPF/                    # WPF Application
│   ├── Views/                         # XAML Views
│   ├── ViewModels/                    # MVVM ViewModels
│   ├── Converters/                    # Value Converters
│   ├── Styles/                        # XAML Styles
│   └── appsettings.json              # Configuration
├── FUMiniHotelSystem.Business/        # Business Layer
│   └── Services/                      # Business Services
└── FUMiniHotelSystem.DataAccess/     # Data Access Layer
    ├── Models/                        # Data Models
    ├── Interfaces/                    # Repository Interfaces
    └── Repositories/                  # Repository Implementations
```

## Key Components

### Data Models
- **Customer**: Customer information and authentication
- **Room**: Room details and availability
- **RoomType**: Room categories and descriptions
- **Booking**: Reservation information

### Services
- **AuthenticationService**: User login and role management
- **CustomerService**: Customer CRUD operations
- **RoomService**: Room management and filtering
- **BookingService**: Reservation management

### UI Features
- **Modern Design**: Clean, professional interface
- **Responsive Layout**: Adaptive to different screen sizes
- **Data Validation**: Real-time input validation
- **Error Handling**: User-friendly error messages

## Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET 8 SDK
- Windows 10/11

### Installation
1. Clone the repository
2. Open `StudentName_ClassCode_A01.sln` in Visual Studio
3. Build the solution (Ctrl+Shift+B)
4. Run the application (F5)

### Default Login Credentials
- **Admin**: admin@FUMiniHotelSystem.com / @@abc123@@
- **Customer**: Use any of the sample customer accounts

## Usage

### Admin Functions
1. **Customer Management**: Add, edit, delete, and search customers
2. **Room Management**: Manage room inventory and pricing
3. **Reports**: Generate booking reports by date range
4. **Statistics**: View business analytics

### Customer Functions
1. **Profile Management**: Update personal information
2. **Booking History**: View past and current reservations
3. **New Bookings**: Create new room reservations

## Technical Highlights

### LINQ Queries
- Advanced data filtering and searching
- Complex joins and aggregations
- Performance-optimized queries

### Data Validation
- Input sanitization
- Business rule enforcement
- Error message localization

### Modern UI/UX
- Material Design principles
- Responsive layouts
- Accessibility features

## Development Notes

### Code Quality
- **Clean Architecture**: Separation of concerns
- **SOLID Principles**: Maintainable and extensible code
- **Error Handling**: Comprehensive exception management
- **Documentation**: Well-documented codebase

### Performance
- **In-Memory Database**: Fast data access
- **Efficient Queries**: Optimized LINQ operations
- **Lazy Loading**: On-demand data loading

## Future Enhancements
- Database integration (SQL Server)
- Advanced reporting features
- Email notifications
- Payment processing
- Mobile application

## License
This project is developed for educational purposes as part of PRN212 Assignment 1.

## Contact
For questions or support, please contact the development team.

---
**FUMiniHotelSystem v1.0.0** - Built with ❤️ using WPF and .NET 8

🚗 Online Vehicle Parking System (ASP.NET Core MVC + MySQL)

This is a web-based Parking Management System built using ASP.NET Core MVC & MySQL that allows users to book parking slots online and admins to manage slots and bookings.

✨ Features
👤 User Features

✅ Register / Login

✅ View available parking slots

✅ Book parking slot

✅ View booked slots (My Bookings)

✅ Cancel booking (slot becomes free again)

👨‍💻 Admin Features

✅ Manage parking slots (Add / Update / Remove)

✅ View all bookings

✅ Manage users

🛠 Tech Stack
Component	Technology
Framework	ASP.NET Core MVC (6/7/8 supported)
Language	C#
Database	MySQL (XAMPP)
Frontend	Razor Views, Bootstrap, HTML, CSS
ORM / DB Access	ADO.NET or EF Core
IDE	Visual Studio / VS Code
📦 Required NuGet Packages

Run the following in NuGet Console:

✅ Database Drivers
Install-Package MySql.Data


OR recommended async library:

Install-Package MySqlConnector

✅ (Optional) If using Entity Framework Core
Install-Package Microsoft.EntityFrameworkCore
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Pomelo.EntityFrameworkCore.MySql


⚙️ Configuration

Update appsettings.json:

"ConnectionStrings": {
  "DefaultConnection": "server=localhost;database=parkingdb;uid=root;pwd=;"
}

📥 Installation Guide
✅ Install Tools Required
Tool	Version
XAMPP	Latest (for MySQL)
.NET SDK	.NET 6 / 7 / 8
Visual Studio / VS Code	Latest
MySQL Workbench (optional)	Latest
▶️ How To Run the Project
Step-1: Start MySQL Server

Open XAMPP → Start Apache & MySQL

Step-2: Import Database

Go to phpMyAdmin → Import → Select .sql file (or run above queries)

Step-3: Restore NuGet Packages

VS / VS Code terminal:

dotnet restore

Step-4: Run Project
dotnet run


Or click Run / IIS Express in Visual Studio.

Then open:

http://localhost:5266

🔐 Demo Login Credentials
Role	Username	Password
Admin	admin	admin123 (Set manually in DB)
User	test	test123 (After register)

Change passwords for production use

📁 Folder Structure
OnlineVehicleParkingSystem/
│-- Controllers/
│-- Models/
│-- Views/
│-- wwwroot/
│-- appsettings.json
│-- Program.cs
│-- README.md


🚀 Future Improvements

Online payment system

Email/SMS booking alerts

Real-time slot occupancy system

Timer based auto slot release
# DVLD System

![Status](https://img.shields.io/badge/status-in%20development-yellow)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Language](https://img.shields.io/badge/language-C%23-239120)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)
![Database](https://img.shields.io/badge/database-SQL%20Server-CC2927)
![License](https://img.shields.io/badge/license-MIT-green)

## Overview

The DVLD Project (Driving License and Test Management System) is a Windows Forms application built with C# and .NET Framework. It facilitates the management of driving license applications, tests, appointments, and user information. The system is designed to streamline administrative tasks for driving license authorities and provide a centralized database for record management.

### Key functionalities include:

- Application management (add, update, view, delete)
- Test appointment scheduling and tracking
- User management and role-based access
- License replacement and renewal handling
- Integration with backend database for persistent storage

## 🖥️ Screenshots

**Login Page**

Users authenticate with their credentials before accessing the system, with an optional "Remember Me" setting.

![DVLD Login Page](assets/Login.png)

**Main Window**

The main window provides quick access to the core modules of the system — Applications, People, Drivers, Users, and Account Settings — from a single ribbon-style menu.

![DVLD Main Window](assets/Main-Window.png)

## ✨ Features

- **Application Management** — Create, update, and manage driving license applications.
- **Test Appointment Management** — Schedule and manage applicant test appointments.
- **License Issuance** — Handle replacements, renewals, and new license issuance.
- **User Management** — Role-based access (Admin, Officer, User) and user account management.
- **Reporting** — Generate reports on applicants, tests, and licenses.
- **Validation & Security** — Data validation, foreign key constraints, and secure login mechanism.

## 🛠️ Technologies Used

- **Programming Language:** C# (.NET Framework)
- **UI Framework:** Windows Forms
- **Database:** Microsoft SQL Server
- **ORM / Data Access:** ADO.NET
- **Tools:** Visual Studio 2022

## 📋 System Requirements

- Windows 10 or higher
- .NET Framework 4.8 or higher
- SQL Server 2016 or higher
- Visual Studio 2022 (for development)

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/<your-username>/DVLD-System.git
   ```
2. Restore the database using the provided `.bak` file (if included) in SQL Server Management Studio.
3. Update the connection string in `App.config` to point to your SQL Server instance.
4. Open the solution in Visual Studio 2022.
5. Build and run the project.

## 📄 License

This project is licensed under the **MIT License**.

Copyright (c) 2026 Mazen Eltelbany

## 👤 Author

**Mazen Eltelbany**
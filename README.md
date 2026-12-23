KindredCare — Childcare & Sponsor Enrollment Management System

**KindredCare** is a full-stack Database Management Systems (DBMS) project built to streamline childcare, program, donation, and sponsor enrollment workflows. It pairs a multi-page web interface with a .NET backend API (`KindredCareApi`) and a relational **Microsoft SQL Server (SSMS)** database.

---

## Table of Contents
- [Overview](#overview)
- [Database Theory & Design Concepts](#database-theory--design-concepts)
- [System Architecture](#system-architecture)
- [Key Features & Modules](#key-features--modules)
- [Project Structure](#project-structure)
- [Tech Stack](#tech-stack)
- [Setup & Running Locally](#setup--running-locally)
- [Documentation](#documentation)
- [Author](#author)

---

## Overview

Managing child records, welfare programs, donations, and feedback across disconnected spreadsheets leads to redundancy, inconsistent updates, and weak reporting. **KindredCare** centralizes these operations into a structured relational database backed by a REST API and an intuitive browser-based dashboard.

---

## Database Theory & Design Concepts

- **Relational Schema & Integrity:** Structured around normalized tables connected with primary keys (PK) and foreign keys (FK) to maintain referential integrity and minimize data redundancy.
- **CRUD & Transaction Consistency:** API endpoints communicate with SQL Server via `Microsoft.Data.SqlClient` to support reliable create, read, update, and delete operations across entities.
- **Separation of Concerns (3-Tier Architecture):**
  1. **Presentation Layer:** Static multi-page HTML/CSS/JS interface for users and administrators.
  2. **Application Layer:** .NET Web API (`KindredCareApi`) handling request routing, business logic, and database connectivity.
  3. **Data Layer:** Microsoft SQL Server (managed through SSMS) storing persistent records.

---

## System Architecture

```text
[ Browser UI (HTML/CSS/JS) ]
            │
            ▼  HTTP / JSON
[ KindredCareApi (.NET Backend) ]
            │
            ▼  Microsoft.Data.SqlClient
[ Microsoft SQL Server (SSMS) ]
Key Features & ModulesHome & Login (index.html, login.html): Entry portal and authentication interface.Dashboard (dashboard.html): Central overview for navigating system modules.Children Management (children.html): Viewing and managing child enrollment records.Programs (programs.html): Organizing and tracking available care/support programs.Donations (donations.html): Recording and monitoring sponsor contributions.Feedback (feedback.html): Collecting and reviewing user feedback entries.Reports (reports.html): Generating summary views and reporting insights.Project StructureDBMS PROJECT/
├── KindredCareApi/
│   ├── Program.cs                  # API entry point & route configuration
│   ├── KindredCareApi.csproj       # .NET project configuration
│   ├── KindredCareApi.http         # HTTP request testing file
│   ├── appsettings.json            # App configuration & DB connection string
│   └── Properties/
│       └── launchSettings.json     # Local launch profiles
├── index.html                      # Landing page
├── login.html                      # Login page
├── dashboard.html                  # Main dashboard
├── children.html                   # Children module
├── programs.html                   # Programs module
├── donations.html                  # Donations module
├── feedback.html                   # Feedback module
├── reports.html                    # Reports module
├── style.css                       # Stylesheet
├── script.js                       # Client-side logic & API integration
├── KindredCare_Final.pdf           # Final DBMS project documentation
└── README.md                       # Repository documentation
(Note: Exclude bin/ and obj/ build folders using .gitignore before pushing.)Tech StackFrontend: HTML5, CSS3, Vanilla JavaScriptBackend API: C# / ASP.NET (KindredCareApi)Database: Microsoft SQL Server (SSMS) with Microsoft.Data.SqlClientDocumentation: PDF Report (KindredCare_Final.pdf)Setup & Running Locally1. Database Setup (SSMS)Open SQL Server Management Studio (SSMS).Create or restore the KindredCare database and run your table/schema scripts.Update the connection string inside KindredCareApi/appsettings.json to match your local SQL Server instance (do not commit real passwords).2. Run the Backend APIBashcd "DBMS PROJECT/KindredCareApi"
dotnet restore
dotnet run
3. Open the FrontendOpen index.html (or dashboard.html) in a web browser and ensure the API base URL in script.js matches the port shown by dotnet run.DocumentationKindredCare_Final.pdf — Complete final project report covering schema design, database concepts, and implementation details.AuthorBisma SaharBachelor of Science in Information Technology (BS IT — Section 5A)Bahria University, Islamabad Campus

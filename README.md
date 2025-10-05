<div align="center">

<img src="src/TicketTrail.Presentation/wwwroot/images/white-logo.svg#gh-dark-mode-only" alt="TicketTrail Logo" width="300"/>
<img src="src/TicketTrail.Presentation/wwwroot/images/dark-logo.svg#gh-light-mode-only" alt="TicketTrail Logo" width="300"/>

# Intelligent Issue and Project Management

![Version](https://img.shields.io/badge/version-1.0.0-blue)
![License](https://img.shields.io/badge/license-MIT-green)
![Framework](https://img.shields.io/badge/framework-ASP.NET%20Core-purple)
![Language](https://img.shields.io/badge/language-C%23-blueviolet)
![Database](https://img.shields.io/badge/database-Microsoft_SQL_Server-CC2927)
![Status](https://img.shields.io/badge/status-active-success)

</div>

## 🚀 Product Overview

**TicketTrail** is a specialized IT issue management solution built for private companies and teams that need a tailored system to optimize internal IT processes. The system is designed to provide fast and structured incident response while adapting to your organization’s unique needs.

### 📋 Why choose TicketTrail?

In today’s business environment, where every minute of downtime can lead to significant losses, TicketTrail offers:

- **Tailored solution** designed for your specific processes and team structure
- **Rapid incident response**, reducing time from detection to resolution
- **Improved cross-team communication**, eliminating misunderstandings and delays
- **Full traceability** of all actions and decisions
- **Analytics tools** to identify recurring issues and weak points in the system

## ✨ Key Features

### 🛡️ Incident Management
- **Fast logging** of issues with detailed information and categorization
- **Intelligent status tracking** with customizable stages
- **Root cause analysis** to prevent future incidents
- **Report generation** with key metrics and trends

### 📊 Project Management
- **Integrated teamwork** with clear task ownership
- **Detailed tracking** of progress and resources
- **Visualization of project metrics** with intuitive charts
- **Dependency management** across projects and tasks

### 🎯 Task System
- **Structured organization** of all issues and requests
- **Intelligent prioritization** based on business needs
- **Automatic notifications** to responsible stakeholders
- **Rich documentation** with attachments and history

### 📄 Document Management
- **Centralized repository** for all project documents
- **Version control** with change history
- **Secure access** with role-based permissions
- **Fast search** and information retrieval

### 👥 User Roles

TicketTrail supports distinct user roles that mirror your team’s real structure:

- **Administrators**: Manage system infrastructure, user roles, and access
- **Project Managers**: Coordinate teams and track progress
- **QA Testers**: Report quality issues and test fixes
- **Developers**: Resolve technical issues and analyze root causes

## 🏗️ Technical Architecture

TicketTrail follows a modern multi-layered architecture that provides flexibility, scalability, and easy maintenance:

- **TicketTrail.Presentation**: Adaptive UI optimized for swift response
- **TicketTrail.Services**: Modular, extensible business logic
- **TicketTrail.Data**: Efficient and secure data access layer
- **TicketTrail.Common**: Shared components and helpers

### 💻 Technologies Used

- **Backend**: ASP.NET Core with C# — enterprise-grade performance and stability
- **Frontend**: ASP.NET MVC with Razor views — modern and responsive UI
- **Database**: Entity Framework Core — flexible ORM with multi-database support
- **Authentication**: Secure cookie-based system with flexible access rules
- **UML & Lucidchart**: Professional process design and visualization
- **PDF generation**: Export professional reports and documents

## 🎥 Demo video showing the project

[![Watch the video](https://img.youtube.com/vi/vY75BOk3LS4/maxresdefault.jpg)](https://youtu.be/vY75BOk3LS4)

## 🚀 Installation and Setup

### 📋 System Requirements
- **.NET 6.0 SDK** or newer
- **SQL Server 2019** or a compatible database
- **Visual Studio 2022** or JetBrains Rider

### 💾 Installation Steps

#### 1. Clone the repository
```bash
git clone https://github.com/codingburgas/2425-dzi-csharp-BozhidarBoyadzhiev.git
cd 2425-dzi-csharp-BozhidarBoyadzhiev
```

#### 2. Configure the database
Open `appsettings.json` and set your database connection string:
```json
"ConnectionStrings": {
"DefaultConnection": "Server={server-name};Database=TicketTrail;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

#### 3. Apply database migrations
```bash
dotnet ef database update
```

#### 4. Run the application
```bash
dotnet build
dotnet run --project src/TicketTrail.Presentation/TicketTrail.Presentation.csproj
```

### ⚙️ Advanced Configuration

The system supports detailed configuration via `appsettings.json`:

- **Database connection**: Support for various database providers
- **Authentication settings**: Password rules, sessions, and lockout options
- **Storage paths**: Customize locations for attachments
- **Notification settings**: Configure email server and message templates
- **Logging**: Detailed settings for tracking system events

## 📈 Roadmap

Our product roadmap includes:

- **Mobile app**: Track issues on the go
- **Advanced analytics**: Predict potential problems
- **Automated workflows**: Faster resolution of common issues

## 📜 Assignment

This project implements the following assignment: <a href="Docs/Assignment.docx" download="Assignment.docx">Download</a>

---

<div align="center">
  <img src="src/TicketTrail.Presentation/wwwroot/images/logo-mini.svg" alt="TicketTrail Logo" width="100"/>
  <br>
  <i>Build a more effective IT team with TicketTrail</i>
</div>

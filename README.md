# Umbraco 13 Practice - Setup & Configuration Guide

## Overview

This project is a practice implementation of **Umbraco 13 CMS** built on **.NET 8**, designed to learn the fundamentals of the Umbraco platform. The application is configured with SQL Server as the database backend and uses Git for version control.

**Repository:** https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice  
**Current Branch:** `feature/module-1-setup`  
**Framework:** .NET 8  
**CMS Version:** Umbraco 13

---

## ?? Table of Contents

1. [Git Commands Used](#git-commands-used)
2. [Branch Creation](#branch-creation)
3. [Project Folder Structure](#project-folder-structure)
4. [Initial Configuration](#initial-configuration)
5. [System Requirements](#system-requirements)
6. [Getting Started](#getting-started)
7. [Database Configuration](#database-configuration)
8. [Commit Conventions](#commit-conventions)
9. [Troubleshooting](#troubleshooting)

---

## ?? Git Commands Used

### Repository Initialization

```bash
# Clone the repository (first time)
git clone https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice.git

# Navigate to project directory
cd Umbraco-13-Practice
```

### Local Git Configuration

```bash
# Set username locally
git config user.name "Your Name"

# Set email locally
git config user.email "your.email@example.com"

# Verify configuration
git config --list --local
```

### Branch Creation and Management

```bash
# List local branches
git branch

# List all branches (local and remote)
git branch -a

# Create a new local branch
git branch feature/module-1-setup

# Switch to the new branch
git checkout feature/module-1-setup

# Create and switch to a branch in one command (preferred)
git checkout -b feature/module-1-setup

# Delete a local branch
git branch -d branch-name

# Delete a remote branch
git push origin --delete branch-name
```

### Synchronization with Remote Repository

```bash
# Fetch updates from remote (no merge)
git fetch origin

# Pull latest changes from remote
git pull origin main

# Push branch to remote repository
git push origin feature/module-1-setup

# Set up tracking for remote branch
git push --set-upstream origin feature/module-1-setup
# or shorthand:
git push -u origin feature/module-1-setup

# Pull with rebase (cleaner history)
git pull --rebase origin main
```

### Daily Workflow

```bash
# Check current status
git status

# Stage all changes
git add .

# Stage specific file
git add path/to/file

# Create a commit
git commit -m "feat: Add module description"

# View commit log
git log --oneline -10

# View changes not staged
git diff

# View staged changes
git diff --staged

# Undo last commit (keep changes)
git reset --soft HEAD~1

# Undo last commit (discard changes)
git reset --hard HEAD~1

# Stash changes temporarily
git stash

# Apply stashed changes
git stash pop
```

---

## ?? Branch Creation

### Step-by-Step Process

#### 1. **Remote Repository Setup**
- **Origin URL:** `https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice`
- **Local Location:** `C:\Repos\Umbraco\Umbraco-13-Practice`
- **Main Branch:** `main` (default production branch)

#### 2. **Feature Branch Creation**

```bash
# Create and switch to feature branch in one command
git checkout -b feature/module-1-setup

# This is equivalent to:
git branch feature/module-1-setup
git checkout feature/module-1-setup
```

#### 3. **Branch Purpose**
The `feature/module-1-setup` branch is dedicated to:
- Initial Module 1 configuration
- Core project structure implementation
- Fundamental component setup
- Base architecture establishing

#### 4. **Current Status**

| Aspect | Value |
|--------|-------|
| **Active Branch** | `feature/module-1-setup` |
| **Remote Name** | `origin` |
| **Remote URL** | `https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice` |
| **Tracking Branch** | `origin/feature/module-1-setup` |
| **Branch Type** | Feature branch |

#### 5. **Recommended Workflow**

```bash
# 1. Ensure you're on the correct branch
git checkout feature/module-1-setup

# 2. Make changes to files

# 3. Check modification status
git status

# 4. Stage your changes
git add .

# 5. Create descriptive commit
git commit -m "feat: Initialize module-1 setup and core configuration"

# 6. Push to remote repository
git push origin feature/module-1-setup

# 7. (When ready) Create a Pull Request on GitHub
# - Go to the repository on GitHub
# - Click "Compare & Pull Request"
# - Add description and request review
# - Merge after approval
```

#### 6. **Best Practices for This Branch**

```bash
# Keep branch updated with main
git fetch origin
git rebase origin/main

# Or merge (alternative approach)
git pull origin main

# Force push after rebase (use with caution)
git push --force-with-lease origin feature/module-1-setup

# View commits in this branch
git log main..feature/module-1-setup

# Create a PR template
# Pull Request Description:
# - What changes were made?
# - Why were they needed?
# - Any breaking changes?
# - Related issues/tasks?
```

---

## ?? Project Folder Structure

### Root Directory Layout

```
Umbraco-13-Practice/
?
??? ?? Program.cs                 # Application entry point
??? ?? appsettings.json           # Configuration file (database, logging)
??? ?? Umbraco-13-Practice.csproj # Project configuration
??? ?? .gitignore                 # Git ignore rules
??? ?? README.md                  # This file
?
??? ?? bin/                       # Compiled binaries (git ignored)
??? ?? obj/                       # Compilation artifacts (git ignored)
?
??? ?? wwwroot/                   # Static web assets
?   ??? ?? css/                   # Stylesheets
?   ??? ?? js/                    # JavaScript files
?   ??? ?? images/                # Image files
?   ??? ?? media/                 # Media uploads
?
??? ?? Views/                     # Razor views and templates
?   ??? ?? Shared/                # Shared layouts
?   ??? ?? Partials/              # Partial views
?   ??? Views.csproj
?
??? ?? App_Data/                  # Application data
?   ??? (Umbraco-specific data)
?
??? ?? App_Plugins/               # Custom plugins and packages
?   ??? ?? CustomPlugin1/
?   ?   ??? package.manifest
?   ?   ??? ?? js/
?   ?   ??? ?? css/
?   ?   ??? ?? views/
?   ??? ...
?
??? ?? umbraco/                   # Umbraco system folder (auto-generated)
    ??? ?? Data/                  # Data storage
    ?   ??? ?? TEMP/              # Temporary files
    ?   ??? ?? CreatedPackages/    # Created packages
    ?   ??? *.sqlite.db            # SQLite database (if applicable)
    ??? ?? Logs/                  # Application logs
    ?   ??? UmbracoTraceLog.*.json # Trace logs
    ?   ??? ...
    ??? ?? Cache/                 # Cache files
    ??? ...
```

### Important Directories Explained

#### **wwwroot/**
Contains all static assets served directly to the browser:
- **css/** - Stylesheet files (Bootstrap, custom styles)
- **js/** - JavaScript files (jQuery, custom scripts)
- **images/** - Static images (logos, icons, backgrounds)
- **media/** - User-uploaded media (photos, documents)

#### **Views/**
Contains all Razor template files:
- **Shared/Layout.cshtml** - Master layout template
- **Partials/** - Reusable partial components
- **grid/** - Block grid editors
- **blocklist/** - Block list configurations

#### **App_Plugins/**
For custom Umbraco plugins and extensions:
- Each plugin has its own folder
- **package.manifest** - Plugin configuration
- **js/** - Plugin JavaScript code
- **css/** - Plugin styling
- **views/** - Plugin UI views

#### **umbraco/Logs/**
Stores diagnostic and trace logs:
- **UmbracoTraceLog.*.json** - JSON formatted trace logs
- Useful for debugging issues
- Automatically rotated

---

## ?? Initial Configuration

### appsettings.json Overview

The configuration file is divided into key sections:

```json
{
  "$schema": "appsettings-schema.json",
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "Microsoft.Hosting.Lifetime": "Information",
        "System": "Warning"
      }
    }
  },
  "Umbraco": {
    "CMS": {
      "Global": {
        "Id": "9d38d18a-a868-482c-adac-0412a47a19f2",
        "SanitizeTinyMce": true
      },
      "Content": {
        "AllowEditInvariantFromNonDefault": true,
        "ContentVersionCleanupPolicy": {
          "EnableCleanup": true
        }
      },
      "Unattended": {
        "UpgradeUnattended": true
      },
      "Security": {
        "AllowConcurrentLogins": false
      }
    }
  },
  "ConnectionStrings": {
    "umbracoDbDSN": "Server=ANDRES-BD;Database=Umbraco-13-Practice;User Id=sa;Password=F1lipe.24*;Encrypt=False;Integrated Security=True",
    "umbracoDbDSN_ProviderName": "Microsoft.Data.SqlClient"
  }
}
```

### Configuration Sections Explained

#### **Serilog Configuration**
Controls application logging:
- **Default:** Information level logs
- **Microsoft:** Warning level (reduces noise from framework logs)
- **Hosting:** Information level (keeps startup events)
- **System:** Warning level (only warnings and errors)

```json
"Serilog": {
  "MinimumLevel": {
    "Default": "Information",
    "Override": {
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information",
      "System": "Warning"
    }
  }
}
```

#### **Umbraco CMS Configuration**

**Global Settings:**
```json
"Global": {
  "Id": "9d38d18a-a868-482c-adac-0412a47a19f2",
  "SanitizeTinyMce": true
}
```
- **Id** - Unique identifier for this Umbraco installation
- **SanitizeTinyMce** - Security feature to sanitize editor content

**Content Settings:**
```json
"Content": {
  "AllowEditInvariantFromNonDefault": true,
  "ContentVersionCleanupPolicy": {
    "EnableCleanup": true
  }
}
```
- **AllowEditInvariantFromNonDefault** - Allow editing neutral culture content from non-default language
- **EnableCleanup** - Automatically clean up old content versions

**Unattended Settings:**
```json
"Unattended": {
  "UpgradeUnattended": true
}
```
- **UpgradeUnattended** - Allow automatic database upgrades without user interaction

**Security Settings:**
```json
"Security": {
  "AllowConcurrentLogins": false
}
```
- **AllowConcurrentLogins** - Prevent multiple simultaneous logins by same user (security best practice)

#### **Connection Strings**

Database connection configuration:
```json
"ConnectionStrings": {
  "umbracoDbDSN": "Server=ANDRES-BD;Database=Umbraco-13-Practice;User Id=sa;Password=F1lipe.24*;Encrypt=False;Integrated Security=True",
  "umbracoDbDSN_ProviderName": "Microsoft.Data.SqlClient"
}
```

**Connection Details:**
| Property | Value |
|----------|-------|
| Server | ANDRES-BD |
| Database | Umbraco-13-Practice |
| User | sa |
| Provider | Microsoft.Data.SqlClient |
| Authentication | SQL Server Authentication |
| Encryption | Disabled |

---

## ?? System Requirements

### Software Requirements

| Component | Requirement | Status |
|-----------|-------------|--------|
| **Framework** | .NET 8 | ? Required |
| **Database** | SQL Server 2016+ | ? Configured |
| **IDE** | Visual Studio 2022+ | ? Recommended |
| **Git** | Version 2.40+ | ? Required |
| **Node.js** | 16+ (for Build tools) | ?? Optional |

### Hardware Requirements

- **Processor:** Quad-core 2.0 GHz or higher
- **RAM:** Minimum 8 GB (16 GB recommended)
- **Disk Space:** 2 GB for project + 5 GB for database
- **Network:** Internet connection for NuGet restore

### Required NuGet Packages

Core packages included in the project:

```xml
<!-- Umbraco CMS -->
<PackageReference Include="Umbraco.Cms" Version="13.x.x" />

<!-- Entity Framework Core -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.x.x" />

<!-- SQL Server Provider -->
<PackageReference Include="Microsoft.Data.SqlClient" Version="5.x.x" />

<!-- Logging -->
<PackageReference Include="Serilog" Version="3.x.x" />
<PackageReference Include="Serilog.AspNetCore" Version="8.x.x" />
```

---

## ?? Getting Started

### Prerequisites Installation

#### 1. Install .NET 8 SDK

```bash
# Download from: https://dotnet.microsoft.com/download/dotnet/8.0
# Verify installation
dotnet --version
```

#### 2. Install SQL Server

```
# Download from: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
# Or use SQL Server Express
# Remember connection string details
```

#### 3. Install Git

```bash
# Download from: https://git-scm.com/
# Verify installation
git --version
```

#### 4. Install Visual Studio 2022

```
# Download from: https://visualstudio.microsoft.com/
# Include: ASP.NET and web development, .NET 8 SDK
```

### Project Setup Steps

#### Step 1: Clone Repository

```bash
git clone https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice.git
cd Umbraco-13-Practice
```

#### Step 2: Switch to Feature Branch

```bash
git checkout feature/module-1-setup
```

#### Step 3: Restore Dependencies

```bash
dotnet restore
```

#### Step 4: Update Database

```bash
dotnet ef database update
# or
dotnet run --migrate
```

#### Step 5: Build Project

```bash
dotnet build
```

#### Step 6: Run Application

```bash
dotnet run
```

**Application URL:** `https://localhost:5001`  
**Umbraco Backoffice:** `https://localhost:5001/umbraco`

#### Step 7: Complete Umbraco Installation

On first run:
1. Navigate to `https://localhost:5001`
2. Complete the Umbraco setup wizard
3. Create admin user credentials
4. Configure content database

### Development Server

```bash
# Run with hot reload (watch mode)
dotnet watch run

# Run with specific port
dotnet run --urls="https://localhost:5001"

# Run in Release mode
dotnet run --configuration Release
```

---

## ??? Database Configuration

### Current Database Setup

```
Server:     ANDRES-BD
Database:   Umbraco-13-Practice
User:       sa
Provider:   Microsoft.Data.SqlClient
Encryption: Disabled
Auth Mode:  SQL Server Authentication
```

### Connection String Details

```
Server=ANDRES-BD;Database=Umbraco-13-Practice;User Id=sa;Password=F1lipe.24*;Encrypt=False;Integrated Security=True
```

**Connection String Components:**

| Component | Description |
|-----------|-------------|
| `Server=ANDRES-BD` | SQL Server instance name |
| `Database=Umbraco-13-Practice` | Database name |
| `User Id=sa` | SQL Server login (system administrator) |
| `Password=F1lipe.24*` | User password |
| `Encrypt=False` | Connection encryption disabled |
| `Integrated Security=True` | Windows authentication (alternative) |

### Database Management

#### Create Database (if needed)

```sql
CREATE DATABASE [Umbraco-13-Practice]
GO

USE [Umbraco-13-Practice]
GO
```

#### Reset Database

```bash
# Drop and recreate
dotnet ef database drop
dotnet ef database update
```

#### View Database

```bash
# SQL Server Management Studio (SSMS)
# Connect to: ANDRES-BD
# Database: Umbraco-13-Practice
```

#### Backup Database

```bash
# Using SSMS: Right-click database > Tasks > Back Up
# or using SQL:
BACKUP DATABASE [Umbraco-13-Practice] 
TO DISK = 'C:\Backups\Umbraco-13-Practice.bak'
```

---

## ?? Commit Conventions

Maintain clean commit history using conventional commits:

### Commit Types

- **feat:** New feature or functionality
- **fix:** Bug fix
- **docs:** Documentation updates
- **style:** Code formatting (no logic changes)
- **refactor:** Code refactoring
- **perf:** Performance improvements
- **test:** Test additions or modifications
- **chore:** Build or dependency updates
- **ci:** CI/CD configuration changes

### Commit Format

```
<type>(<scope>): <subject>

<body>

<footer>
```

### Commit Examples

#### Feature Commit

```bash
git commit -m "feat(module-1): Add category management functionality

- Implement category CRUD operations
- Add category repository pattern
- Create category service layer
- Add unit tests for category operations

Closes #45"
```

#### Bug Fix Commit

```bash
git commit -m "fix(dashboard): Fix layout rendering on mobile devices

- Adjust CSS media queries
- Fix button alignment
- Test on multiple screen sizes"
```

#### Documentation Commit

```bash
git commit -m "docs(readme): Update installation instructions"
```

#### Refactoring Commit

```bash
git commit -m "refactor(content-service): Simplify query logic

- Extract common filter methods
- Improve code readability
- Reduce cyclomatic complexity"
```

### Git Log Viewing

```bash
# View commits in one line
git log --oneline -10

# View commits with branch graph
git log --graph --oneline --all

# View commits by author
git log --author="Name"

# View commits for specific file
git log -- path/to/file.cs

# View commits since date
git log --since="2 weeks ago"
```

---

## ?? Troubleshooting

### Common Issues and Solutions

#### Issue 1: Database Connection Failed

**Error:** `Cannot open database "Umbraco-13-Practice" requested by the login.`

**Solutions:**
```bash
# 1. Verify SQL Server is running
# 2. Check connection string in appsettings.json
# 3. Create database manually:
sqlcmd -S ANDRES-BD -U sa -Q "CREATE DATABASE [Umbraco-13-Practice]"

# 4. Restore database from backup
# 5. Verify SQL Server authentication is enabled
```

#### Issue 2: Port Already in Use

**Error:** `Address already in use.*:5001`

**Solutions:**
```bash
# Use different port
dotnet run --urls="https://localhost:5002"

# Find process using port (Windows)
netstat -ano | findstr :5001

# Kill process
taskkill /PID <PID> /F

# On Linux/Mac
lsof -i :5001
kill -9 <PID>
```

#### Issue 3: NuGet Package Restore Failed

**Error:** `Unable to load the service index for source`

**Solutions:**
```bash
# Clear NuGet cache
dotnet nuget locals all --clear

# Restore with verbose output
dotnet restore --verbosity detailed

# Use specific NuGet source
dotnet restore --source https://api.nuget.org/v3/index.json
```

#### Issue 4: Umbraco Installation Wizard Issues

**Error:** `500 Internal Server Error on first run`

**Solutions:**
1. Check `umbraco/Logs/*.json` for detailed error messages
2. Verify database connectivity
3. Ensure SQL Server authentication is enabled
4. Check file permissions on project folder

**View Logs:**
```bash
# Check trace logs
Get-Content umbraco/Logs/UmbracoTraceLog.*.json

# Follow logs in real-time (PowerShell)
Get-Content umbraco/Logs/UmbracoTraceLog.*.json -Wait
```

#### Issue 5: Git Branch Conflicts

**Error:** `conflict: Your local changes would be overwritten by merge`

**Solutions:**
```bash
# Stash changes
git stash

# Pull latest
git pull origin main

# Apply changes back
git stash pop

# Or discard local changes
git reset --hard HEAD
git pull origin main
```

### Useful Debug Commands

```bash
# Check all configuration
dotnet user-secrets list

# View ASP.NET Core environment
$env:ASPNETCORE_ENVIRONMENT = "Development"

# Enable detailed logging
# Add to appsettings.json:
# "Serilog": { "MinimumLevel": { "Default": "Debug" } }

# View database tables
# In SSMS: Right-click database > New Query > SELECT * FROM sys.tables
```

### Getting Help

1. **Check Umbraco Documentation:** https://docs.umbraco.com/
2. **GitHub Issues:** https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice/issues
3. **Umbraco Community:** https://our.umbraco.com/
4. **Stack Overflow:** Tag questions with `umbraco` and `umbraco-13`

---

## ?? Additional Resources

### Documentation Links

- [Umbraco 13 Official Docs](https://docs.umbraco.com/)
- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Git Documentation](https://git-scm.com/doc)
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)

### Useful Tools

- **Visual Studio 2022** - IDE
- **SQL Server Management Studio** - Database management
- **Git Bash** - Git command line
- **Postman** - API testing
- **Visual Studio Code** - Lightweight editor

### Learning Resources

- Umbraco Certified Training
- Microsoft Learn Modules
- YouTube tutorials
- Community blogs and articles

---

## ?? Contributing

### Before Contributing

1. Ensure you're on `feature/module-1-setup` branch
2. Create a new feature branch for your work
3. Follow commit conventions
4. Test your changes thoroughly
5. Push to your branch
6. Create a Pull Request

### Pull Request Template

```markdown
## Description
Brief description of changes

## Type of Change
- [ ] New feature
- [ ] Bug fix
- [ ] Breaking change
- [ ] Documentation update

## Testing
- [ ] Unit tests added
- [ ] Manual testing completed
- [ ] No errors in console

## Checklist
- [ ] Code follows style guidelines
- [ ] Comments added for complex logic
- [ ] Documentation updated
- [ ] Tests pass locally
```

---

## ?? License

This project is part of Umbraco 13 Fundamentals Practice. Check the repository for license details.

---

## ?? Contact & Support

- **GitHub:** https://github.com/andresbertrand
- **Repository:** https://github.com/andresbertrand/Umbraco-13-Fundamentals-Practice
- **Issues:** Report bugs via GitHub Issues
- **Email:** Submit through GitHub profile

---

**Last Updated:** January 19, 2026  
**Version:** 1.0.0  
**Status:** Active Development (feature/module-1-setup)

---

## ?? Project Roadmap

### Current Phase
- ? Initial project setup
- ? Database configuration
- ? Git workflow establishment
- ?? Module 1 configuration (IN PROGRESS)

### Upcoming Phases
- [ ] Core functionality implementation
- [ ] API development
- [ ] Testing suite
- [ ] Documentation completion
- [ ] Deployment preparation

---

**Happy Coding! ??**

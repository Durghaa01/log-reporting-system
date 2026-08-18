# Log Reporting System

Diploma Final Year Project developed as a **pair project**, using **Lembaga Air Perak as a case study**.

The Log Reporting System is a Windows desktop application for staff log/report submission and administrator management of staff information and submitted reports.

## Key Features

- Administrator and staff login
- Staff registration and profile management
- Staff search, update, and deletion
- Log report submission with image evidence
- Report viewing and location-based search/filtering
- Print / save-related reporting functionality
- Administrator password reset

## Tech Stack

- **Language:** VB.NET
- **UI:** Windows Forms
- **Framework:** .NET 5.0 Windows
- **Database:** Microsoft SQL Server
- **Database Access:** System.Data.SqlClient
- **Development:** Microsoft Visual Studio
- **Reporting / Export:** Microsoft Office Interop, ClosedXML

## Architecture

![System Architecture](docs/log-reporting-architecture.png)

## Documentation

📄 [Project Notes](docs/project-notes.md)

## Project Context

- **Project Type:** Diploma Final Year Project
- **Team Size:** 2 students
- **Case Study:** Lembaga Air Perak
- **Platform:** Windows desktop application

> Lembaga Air Perak was used as the project case study only. This was not an official client project.

## Local Configuration

The original project used a machine-specific SQL Server instance. Before running the application, replace `YOUR_SQL_SERVER` in the connection strings with the name of your local SQL Server instance and ensure the required `LogSystem` database is available.

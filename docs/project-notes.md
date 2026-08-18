# Project Notes — Log Reporting System

## Overview

The Log Reporting System is a Windows desktop application developed as a two-person Diploma Final Year Project. Lembaga Air Perak was used as the case study for the project.

The system was designed to support staff log/report submission and administrator management of staff information and submitted reports.

## Project Context

- **Project Type:** Diploma Final Year Project
- **Team Size:** 2 students
- **Case Study:** Lembaga Air Perak
- **Application Type:** Windows desktop application
- **Development Platform:** Visual Studio / VB.NET Windows Forms
- **Database:** Microsoft SQL Server

Lembaga Air Perak was used as a case study only and was not a client for the project.

## Main Users

### Administrator
Administrators can manage staff records, review submitted reports, reset administrator credentials, and access administrative functions.

### Staff
Staff members authenticate using their Staff ID and submit location-based log reports with supporting information and an image.

## Main Features

- Administrator and staff authentication
- Staff registration
- Staff information search and management
- Staff profile update and deletion
- Log report submission with image evidence
- Report search and filtering
- Report viewing
- Print / save-related reporting functionality
- Administrator password reset

## Technology

- Visual Basic .NET (VB.NET)
- Windows Forms
- .NET 5.0 Windows
- Microsoft SQL Server
- System.Data.SqlClient
- Microsoft Visual Studio
- Microsoft Office Interop
- ClosedXML

## Database Structure

The source code uses the following main database tables:

- `Admin_Login1`
- `Staff_Register`
- `Log_Report`

## System Flow

1. The user launches the application.
2. The user selects Administrator or Staff access.
3. Administrators manage staff information and review reports.
4. Staff authenticate using their Staff ID.
5. Staff submit a log report containing location, description, image, and date information.
6. The application stores and retrieves records through SQL Server.
7. Administrators can search, review, print, or save relevant records.

## Architecture

The system uses a Windows Forms desktop interface connected to a Microsoft SQL Server database. Application forms handle authentication, staff management, log report submission, report viewing, search/filtering, and reporting functions.

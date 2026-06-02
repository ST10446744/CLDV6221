# EventEase V9

## Overview

EventEase V9 is an ASP.NET Core MVC web application designed to help event management companies efficiently manage venues, events, and bookings. The system replaces manual scheduling processes with a centralized platform that reduces booking conflicts and improves visibility of venue availability.

The application was developed as part of a cloud computing and web development project and demonstrates the migration of a locally hosted application to Microsoft Azure cloud services.

---

## Features

### Venue Management

* Create, edit, view, and delete venues.
* Upload and display venue images.
* Store venue information including location and capacity.
* Modern card-based venue display.

### Event Management

* Create, edit, view, and delete events.
* Assign events to event types.
* Upload and display event images.
* Manage event details and schedules.

### Booking Management

* Create venue bookings.
* Prevent double-booking conflicts.
* Edit and delete bookings.
* Link bookings to specific events and venues.

### Event Types

* Categorize events using predefined event types.
* Improve search and filtering functionality.

### Search and Filtering

* Search for events.
* Filter by event type.
* Filter by date range.
* Filter by venue availability.

### Cloud Integration

* Azure SQL Database for data storage.
* Azure Blob Storage for image storage.
* Azure App Service for web hosting.

---

## Technologies Used

### Frontend

* HTML5
* CSS3
* Bootstrap 5
* Razor Views

### Backend

* ASP.NET Core MVC
* C#

### Database

* SQL Server LocalDB
* Azure SQL Database
* Entity Framework Core

### Cloud Services

* Azure App Service
* Azure SQL Database
* Azure Storage Account (Blob Storage)

### Development Tools

* Visual Studio 2022
* Git
* GitHub

---

## System Architecture

The application follows the MVC (Model-View-Controller) architecture:

### Models

Represent application data:

* Venue
* Event
* Booking
* EventType

### Views

Provide the user interface using Razor pages and Bootstrap.

### Controllers

Handle user requests and business logic:

* VenuesController
* EventsController
* BookingsController
* EventTypesController

---

## Azure Deployment

The application was migrated from a local environment to Microsoft Azure.

### Azure Resources Used

#### Azure SQL Database

Stores all application data.

#### Azure Storage Account

Stores uploaded venue and event images.

#### Azure App Service

Hosts the deployed web application.

---

## Database Entities

### Venue

* VenueId
* VenueName
* Location
* Capacity
* ImageUrl

### Event

* EventId
* EventName
* EventDate
* Description
* EventTypeId
* VenueId
* ImageUrl

### Booking

* BookingId
* BookingDate
* EventId
* VenueId

### EventType

* EventTypeId
* Name

---

## Installation

### Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/EventEaseV9.git
```

### Open Project

Open the solution file in Visual Studio:

```text
EventEaseV9.sln
```

### Restore Packages

```powershell
dotnet restore
```

### Apply Migrations

```powershell
Update-Database
```

### Run Application

```powershell
dotnet run
```

or press:

```text
F5
```

in Visual Studio.

---

## Learning Outcomes Demonstrated

* ASP.NET Core MVC Development
* Entity Framework Core
* CRUD Operations
* Relational Database Design
* Azure SQL Database Integration
* Azure Blob Storage Integration
* Azure App Service Deployment
* Cloud Migration
* Search and Filtering Functionality
* GitHub Version Control

---

## Future Improvements

* User authentication and authorization.
* Role-based access control.
* Automated email notifications.
* Advanced reporting and analytics.
* Azure Event Grid integration.
* Azure Logic Apps workflow automation.
* Mobile responsive enhancements.

---

## Author

Developed as part of the EventEase Cloud Development Project.

Student

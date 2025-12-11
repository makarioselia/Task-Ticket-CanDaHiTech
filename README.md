# Ticket Management System - ASP.NET MVC 5

## Project Overview
A fully functional ticket management system built with ASP.NET MVC 5, SQL Server, and N-Tier architecture following the pilot task requirements.

## Features
- ✅ **Create Ticket**: Full form with validation
- ✅ **List Tickets**: Table with filtering options
- ✅ **View Details**: Complete ticket information with full date-time
- ✅ **Edit Ticket**: Modify all fields except Ticket ID and Created Date
- ✅ **Home/Dashboard**: Navigation page with statistics
- ✅ **Client & Server Validation**: jQuery + ModelState validation
- ✅ **Filtering**: By Issue Type and Priority
- ✅ **Stored Procedures**: Exclusively used for all data operations
- ✅ **Error Handling**: Comprehensive try-catch at all layers
- ✅ **N-Tier Architecture**: Clear separation of concerns

## Technology Stack
- **Frontend**: ASP.NET MVC 5, Razor Views, Bootstrap 4, jQuery
- **Backend**: .NET Framework 4.7.2, C#
- **Database**: SQL Server 2012+, Stored Procedures
- **Validation**: jQuery Validation, Data Annotations
- **Architecture**: N-Tier (Presentation, BLL, DAL, Models)

## Architecture Details

### N-Tier Structure:
1. **Presentation Layer**: MVC Controllers and Views
   - `TicketController.cs` - Handles all ticket operations
   - Views: Create, Index, Details, Edit, Home

2. **Business Logic Layer (BLL)**: 
   - `TicketBLL.cs` - Business rules and validation logic
   - Input validation, business rules processing

3. **Data Access Layer (DAL)**:
   - `TicketDAL.cs` - Database operations via stored procedures
   - Uses ADO.NET with parameterized queries

4. **Models Layer**:
   - `CustomerTicket.cs` - Main entity model
   - `IssueType.cs` - Lookup model
   - ViewModels for data transfer

### Database Schema:
- **CustomerTickets**: 
  - TicketID (PK, Identity), FullName, MobileNumber, Email, 
  - IssueTypeID (FK), Description, Priority, Status, CreatedDate
- **IssueTypes**:
  - IssueTypeID (PK), IssueTypeName
- **6 Stored Procedures**:
  - `sp_InsertTicket`, `sp_UpdateTicket`, `sp_GetAllTickets`
  - `sp_GetTicketById`, `sp_GetAllIssueTypes`, `sp_GetTicketCountsByStatus`

## Setup Instructions

### Prerequisites:
1. **Visual Studio** 2017 or later
2. **SQL Server** 2012 or later (LocalDB supported)
3. **.NET Framework** 4.7.2 or later

### Step 1: Database Setup
1. Open SQL Server Management Studio (SSMS)
2. Run the provided `TicketManagement_Database.sql` script
3. Verify the database `TicketManagementDB` is created
4. Confirm tables and stored procedures are created

### Step 2: Application Setup
1. Extract the ZIP file to your preferred location
2. Open `TicketManagement.DAL.sln` in Visual Studio
3. Update the connection string in `App.config` if needed:
```xml
<configuration>
  <connectionStrings>
    <add name="TicketDB" 
         connectionString="Server=.;Database=TicketManagementDB;Integrated Security=True;" 
         providerName="System.Data.SqlClient" />
  </connectionStrings>
</configuration>

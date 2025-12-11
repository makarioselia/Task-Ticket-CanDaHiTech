-- Create Database
CREATE DATABASE TicketManagementDB;
GO

USE TicketManagementDB;
GO

-- Create IssueTypes Table
CREATE TABLE IssueTypes (
    IssueTypeID INT IDENTITY(1,1) PRIMARY KEY,
    IssueTypeName NVARCHAR(50) NOT NULL
);
GO

-- Create CustomerTickets Table
CREATE TABLE CustomerTickets (
    TicketID INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    MobileNumber NVARCHAR(20) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    IssueTypeID INT NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Priority NVARCHAR(20) NOT NULL CHECK (Priority IN ('Low', 'Medium', 'High')),
    Status NVARCHAR(20) DEFAULT 'Open' CHECK (Status IN ('Open', 'In Progress', 'Resolved', 'Closed')),
    CreatedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_CustomerTickets_IssueTypes FOREIGN KEY (IssueTypeID) 
        REFERENCES IssueTypes(IssueTypeID)
);
GO

-- Seed IssueTypes
INSERT INTO IssueTypes (IssueTypeName) VALUES
('Technical'),
('Billing'),
('Complaint'),
('General Inquiry'),
('Feature Request'),
('Other');
GO

-- Stored Procedures

-- 1. Insert Ticket
CREATE PROCEDURE sp_InsertTicket
    @FullName NVARCHAR(100),
    @MobileNumber NVARCHAR(20),
    @Email NVARCHAR(100),
    @IssueTypeID INT,
    @Description NVARCHAR(MAX),
    @Priority NVARCHAR(20),
    @TicketID INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO CustomerTickets (
        FullName, 
        MobileNumber, 
        Email, 
        IssueTypeID, 
        Description, 
        Priority, 
        CreatedDate
    ) VALUES (
        @FullName,
        @MobileNumber,
        @Email,
        @IssueTypeID,
        @Description,
        @Priority,
        GETDATE()
    );
    
    SET @TicketID = SCOPE_IDENTITY();
END
GO

-- 2. Update Ticket
CREATE PROCEDURE sp_UpdateTicket
    @TicketID INT,
    @FullName NVARCHAR(100),
    @MobileNumber NVARCHAR(20),
    @Email NVARCHAR(100),
    @IssueTypeID INT,
    @Description NVARCHAR(MAX),
    @Priority NVARCHAR(20),
    @Status NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE CustomerTickets SET
        FullName = @FullName,
        MobileNumber = @MobileNumber,
        Email = @Email,
        IssueTypeID = @IssueTypeID,
        Description = @Description,
        Priority = @Priority,
        Status = @Status
    WHERE TicketID = @TicketID;
END
GO

-- 3. Get All Tickets (with optional filters)
CREATE PROCEDURE sp_GetAllTickets
    @IssueTypeID INT = NULL,
    @Priority NVARCHAR(20) = NULL,
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketID,
        t.FullName,
        t.MobileNumber,
        t.Email,
        t.IssueTypeID,
        i.IssueTypeName,
        t.Description,
        t.Priority,
        t.Status,
        t.CreatedDate
    FROM CustomerTickets t
    INNER JOIN IssueTypes i ON t.IssueTypeID = i.IssueTypeID
    WHERE (@IssueTypeID IS NULL OR t.IssueTypeID = @IssueTypeID)
        AND (@Priority IS NULL OR t.Priority = @Priority)
        AND (@Status IS NULL OR t.Status = @Status)
    ORDER BY t.CreatedDate DESC;
END
GO

-- 4. Get Ticket By ID
CREATE PROCEDURE sp_GetTicketById
    @TicketID INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        t.TicketID,
        t.FullName,
        t.MobileNumber,
        t.Email,
        t.IssueTypeID,
        i.IssueTypeName,
        t.Description,
        t.Priority,
        t.Status,
        t.CreatedDate
    FROM CustomerTickets t
    INNER JOIN IssueTypes i ON t.IssueTypeID = i.IssueTypeID
    WHERE t.TicketID = @TicketID;
END
GO

-- 5. Get All Issue Types
CREATE PROCEDURE sp_GetAllIssueTypes
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT IssueTypeID, IssueTypeName 
    FROM IssueTypes 
    ORDER BY IssueTypeName;
END
GO

CREATE PROCEDURE sp_GetTicketCountsByStatus
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        Status,
        COUNT(*) as TicketCount
    FROM CustomerTickets
    GROUP BY Status
    ORDER BY Status;
END
GO
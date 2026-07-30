/*
============================================================
 File Name: 10_Create_Indexes.sql

 Project:
 Gym Management System

 Description:
 This script creates indexes to improve database performance.

 Purpose:
 - Speed up searching operations.
 - Improve filtering and reporting.
 - Improve JOIN performance.

 Important:
 - Primary Keys already create clustered indexes automatically.
 - These indexes are created for frequently searched columns.

 Database:
 GymManagementSystem

 Version:
 1.0
============================================================
*/


USE GymManagementSystem;
GO



/*
============================================================
 1. Persons Indexes
============================================================
*/


-- Search persons by phone number

CREATE INDEX IX_Persons_PhoneNumber
ON Persons(PhoneNumber);
GO



-- Search persons by name

CREATE INDEX IX_Persons_Name
ON Persons(LastName, FirstName);
GO



/*
============================================================
 2. Members Indexes
============================================================
*/


-- Search member by RFID card

CREATE INDEX IX_Members_RFIDTagCode
ON Members(RFIDTagCode);
GO



-- Search members by active status

CREATE INDEX IX_Members_IsActive
ON Members(IsActive);
GO



-- Search members by join date

CREATE INDEX IX_Members_JoinDate
ON Members(JoinDate);
GO



/*
============================================================
 3. Employees Indexes
============================================================
*/


-- Search employees by role

CREATE INDEX IX_Employees_EmployeeRoleID
ON Employees(EmployeeRoleID);
GO



-- Search active employees

CREATE INDEX IX_Employees_IsActive
ON Employees(IsActive);
GO



/*
============================================================
 4. Users Indexes
============================================================
*/


-- Login search

CREATE INDEX IX_Users_Username
ON Users(Username);
GO



/*
============================================================
 5. Subscriptions Indexes
============================================================
*/


-- Find subscriptions of a member

CREATE INDEX IX_Subscriptions_MemberID
ON Subscriptions(MemberID);
GO



-- Search active subscriptions

CREATE INDEX IX_Subscriptions_Status
ON Subscriptions(Status);
GO



-- Search by expiration date

CREATE INDEX IX_Subscriptions_EndDate
ON Subscriptions(EndDate);
GO



/*
============================================================
 6. Attendances Indexes
============================================================
*/


-- Member attendance history

CREATE INDEX IX_Attendances_MemberID
ON Attendances(MemberID);
GO



-- Reports by date

CREATE INDEX IX_Attendances_Date
ON Attendances(AttendanceDate);
GO



/*
============================================================
 7. Products Indexes
============================================================
*/


-- Search products by name

CREATE INDEX IX_Products_ProductName
ON Products(ProductName);
GO



-- Inventory checking

CREATE INDEX IX_Products_QuantityInStock
ON Products(QuantityInStock);
GO



-- Category filtering

CREATE INDEX IX_Products_ProductCategoryID
ON Products(ProductCategoryID);
GO



/*
============================================================
 8. Invoices Indexes
============================================================
*/


-- Customer invoices

CREATE INDEX IX_Invoices_PersonID
ON Invoices(PersonID);
GO



-- Reports by invoice date

CREATE INDEX IX_Invoices_InvoiceDate
ON Invoices(InvoiceDate);
GO



-- Employee sales tracking

CREATE INDEX IX_Invoices_CreatedByUserID
ON Invoices(CreatedByUserID);
GO



/*
============================================================
 9. InvoiceItems Indexes
============================================================
*/


-- Retrieve invoice products

CREATE INDEX IX_InvoiceItems_InvoiceID
ON InvoiceItems(InvoiceID);
GO



-- Product sales reports

CREATE INDEX IX_InvoiceItems_ProductID
ON InvoiceItems(ProductID);
GO



/*
============================================================
 10. Payments Indexes
============================================================
*/


-- Invoice payment history

CREATE INDEX IX_Payments_InvoiceID
ON Payments(InvoiceID);
GO



-- Payment reports

CREATE INDEX IX_Payments_PaymentDate
ON Payments(PaymentDate);
GO



/*
============================================================
 11. InventoryTransactions Indexes
============================================================
*/


-- Product stock history

CREATE INDEX IX_InventoryTransactions_ProductID
ON InventoryTransactions(ProductID);
GO



-- Inventory reports by date

CREATE INDEX IX_InventoryTransactions_Date
ON InventoryTransactions(TransactionDate);
GO



/*
============================================================
 12. Coaches Indexes
============================================================
*/


CREATE INDEX IX_Coaches_EmployeeID
ON Coaches(EmployeeID);
GO



/*
============================================================
 13. TrainingSessions Indexes
============================================================
*/


-- Find sessions by coach

CREATE INDEX IX_TrainingSessions_CoachID
ON TrainingSessions(CoachID);
GO



-- Calendar view

CREATE INDEX IX_TrainingSessions_Date
ON TrainingSessions(SessionDate);
GO



/*
============================================================
 14. TrainingSessionMembers Indexes
============================================================
*/


-- Members in sessions

CREATE INDEX IX_TrainingSessionMembers_MemberID
ON TrainingSessionMembers(MemberID);
GO



-- Session attendance list

CREATE INDEX IX_TrainingSessionMembers_SessionID
ON TrainingSessionMembers(TrainingSessionID);
GO



/*
============================================================
 15. AuditLogs Indexes
============================================================
*/


-- User activity tracking

CREATE INDEX IX_AuditLogs_UserID
ON AuditLogs(UserID);
GO



-- Audit reports by date

CREATE INDEX IX_AuditLogs_ActionDate
ON AuditLogs(ActionDate);
GO



/*
============================================================
 DATABASE SETUP COMPLETED

 Created:
 ✅ Database
 ✅ Tables
 ✅ Primary Keys
 ✅ Unique Constraints
 ✅ Check Constraints
 ✅ Foreign Keys
 ✅ Default Constraints
 ✅ Descriptions
 ✅ Default Data
 ✅ Indexes

 GymManagementSystem Database is ready.
============================================================
*/
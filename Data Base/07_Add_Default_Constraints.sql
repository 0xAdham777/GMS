/*
============================================================
 File Name: 07_Add_Default_Constraints.sql

 Project:
 Gym Management System

 Description:
 This script adds all DEFAULT constraints.

 Purpose:
 Automatically assign default values when inserting records.

 Important:
 - Tables, Primary Keys, Unique Constraints,
   Check Constraints and Foreign Keys must exist.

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
 1. Employees Default Constraints
============================================================
*/


-- New employees are active by default

ALTER TABLE Employees
ADD CONSTRAINT DF_Employees_IsActive
DEFAULT (1)
FOR IsActive;
GO



/*
============================================================
 2. Members Default Constraints
============================================================
*/


-- New members are active by default

ALTER TABLE Members
ADD CONSTRAINT DF_Members_IsActive
DEFAULT (1)
FOR IsActive;
GO


-- Join date is the current date

ALTER TABLE Members
ADD CONSTRAINT DF_Members_JoinDate
DEFAULT (CONVERT(DATE, GETDATE()))
FOR JoinDate;
GO



/*
============================================================
 3. Users Default Constraints
============================================================
*/


-- User accounts are active by default

ALTER TABLE Users
ADD CONSTRAINT DF_Users_IsActive
DEFAULT (1)
FOR IsActive;
GO



/*
============================================================
 4. Subscriptions Default Constraints
============================================================
*/


-- New subscriptions start with all sessions available
-- This value will normally be filled from application logic

ALTER TABLE Subscriptions
ADD CONSTRAINT DF_Subscriptions_RemainingSessions
DEFAULT (0)
FOR RemainingSessions;
GO


-- Default subscription status:
-- 0 = Expired
-- Application will update status according to dates

ALTER TABLE Subscriptions
ADD CONSTRAINT DF_Subscriptions_Status
DEFAULT (0)
FOR Status;
GO



/*
============================================================
 5. Attendances Default Constraints
============================================================
*/


-- Attendance time is automatically recorded

ALTER TABLE Attendances
ADD CONSTRAINT DF_Attendances_AttendanceDate
DEFAULT (GETDATE())
FOR AttendanceDate;
GO



/*
============================================================
 6. Invoices Default Constraints
============================================================
*/


ALTER TABLE Invoices
ADD CONSTRAINT DF_Invoices_InvoiceDate
DEFAULT (GETDATE())
FOR InvoiceDate;
GO


-- New invoice without discount

ALTER TABLE Invoices
ADD CONSTRAINT DF_Invoices_DiscountAmount
DEFAULT (0)
FOR DiscountAmount;
GO



/*
============================================================
 7. Payments Default Constraints
============================================================
*/


ALTER TABLE Payments
ADD CONSTRAINT DF_Payments_PaymentDate
DEFAULT (GETDATE())
FOR PaymentDate;
GO



/*
============================================================
 8. InventoryTransactions Default Constraints
============================================================
*/


ALTER TABLE InventoryTransactions
ADD CONSTRAINT DF_InventoryTransactions_Date
DEFAULT (GETDATE())
FOR TransactionDate;
GO



/*
============================================================
 9. TrainingSessionMembers Default Constraints
============================================================
*/


ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT DF_TrainingSessionMembers_JoinDate
DEFAULT (GETDATE())
FOR JoinDate;
GO


-- Status:
-- 0 = Cancelled
-- 1 = Confirmed
-- 2 = Attended

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT DF_TrainingSessionMembers_Status
DEFAULT (1)
FOR Status;
GO



/*
============================================================
 10. AuditLogs Default Constraints
============================================================
*/


ALTER TABLE AuditLogs
ADD CONSTRAINT DF_AuditLogs_ActionDate
DEFAULT (GETDATE())
FOR ActionDate;
GO
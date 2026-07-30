/*
============================================================
 File Name: 05_Add_Check_Constraints.sql

 Project:
 Gym Management System

 Description:
 This script adds all CHECK constraints.

 Purpose:
 Enforce business rules at database level.

 Important:
 - Tables, Primary Keys and Unique Constraints must exist.
 - Foreign Keys will be added in the next stage.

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
 1. Persons Check Constraints
============================================================
*/


-- Gender values:
-- 0 = Male
-- 1 = Female

ALTER TABLE Persons
ADD CONSTRAINT CK_Persons_Gender
CHECK (Gender IN (0,1));
GO



/*
============================================================
 2. EmployeeSalaries Check Constraints
============================================================
*/


-- Salary must be positive

ALTER TABLE EmployeeSalaries
ADD CONSTRAINT CK_EmployeeSalaries_Salary
CHECK (Salary > 0);
GO


-- End date must be after start date

ALTER TABLE EmployeeSalaries
ADD CONSTRAINT CK_EmployeeSalaries_DateRange
CHECK (EndDate IS NULL OR EndDate >= StartDate);
GO



/*
============================================================
 3. SubscriptionPlans Check Constraints
============================================================
*/


-- Duration must be positive

ALTER TABLE SubscriptionPlans
ADD CONSTRAINT CK_SubscriptionPlans_DurationDays
CHECK (DurationDays > 0);
GO


-- Number of sessions must be positive
-- and cannot exceed duration days

ALTER TABLE SubscriptionPlans
ADD CONSTRAINT CK_SubscriptionPlans_NumberOfSessions
CHECK
(
    NumberOfSessions > 0
    AND
    NumberOfSessions <= DurationDays
);
GO


-- Price cannot be negative

ALTER TABLE SubscriptionPlans
ADD CONSTRAINT CK_SubscriptionPlans_Price
CHECK (Price >= 0);
GO



/*
============================================================
 4. Subscriptions Check Constraints
============================================================
*/


-- Remaining sessions cannot be negative

ALTER TABLE Subscriptions
ADD CONSTRAINT CK_Subscriptions_RemainingSessions
CHECK (RemainingSessions >= 0);
GO



-- Subscription status:
-- 0 = Expired
-- 1 = Active
-- 2 = Last Day

ALTER TABLE Subscriptions
ADD CONSTRAINT CK_Subscriptions_Status
CHECK (Status IN (0,1,2));
GO



-- End date must be after start date

ALTER TABLE Subscriptions
ADD CONSTRAINT CK_Subscriptions_DateRange
CHECK (EndDate >= StartDate);
GO



/*
============================================================
 5. Attendances Check Constraints
============================================================
*/


-- Attendance Method:
-- 0 = Manual Entry
-- 1 = RFID Turnstile

ALTER TABLE Attendances
ADD CONSTRAINT CK_Attendances_AttendanceMethod
CHECK (AttendanceMethod IN (0,1));
GO



/*
============================================================
 6. Products Check Constraints
============================================================
*/


ALTER TABLE Products
ADD CONSTRAINT CK_Products_PurchasePrice
CHECK (PurchasePrice >= 0);
GO


ALTER TABLE Products
ADD CONSTRAINT CK_Products_SellingPrice
CHECK (SellingPrice >= 0);
GO


ALTER TABLE Products
ADD CONSTRAINT CK_Products_QuantityInStock
CHECK (QuantityInStock >= 0);
GO



/*
============================================================
 7. InvoiceItems Check Constraints
============================================================
*/


ALTER TABLE InvoiceItems
ADD CONSTRAINT CK_InvoiceItems_Quantity
CHECK (Quantity > 0);
GO


ALTER TABLE InvoiceItems
ADD CONSTRAINT CK_InvoiceItems_UnitPrice
CHECK (UnitPrice >= 0);
GO



/*
============================================================
 8. InvoiceSubscriptions Check Constraints
============================================================
*/


ALTER TABLE InvoiceSubscriptions
ADD CONSTRAINT CK_InvoiceSubscriptions_Quantity
CHECK (Quantity > 0);
GO


ALTER TABLE InvoiceSubscriptions
ADD CONSTRAINT CK_InvoiceSubscriptions_UnitPrice
CHECK (UnitPrice >= 0);
GO



/*
============================================================
 9. Invoices Check Constraints
============================================================
*/


ALTER TABLE Invoices
ADD CONSTRAINT CK_Invoices_TotalAmount
CHECK (TotalAmount >= 0);
GO


ALTER TABLE Invoices
ADD CONSTRAINT CK_Invoices_DiscountAmount
CHECK (DiscountAmount >= 0);
GO


-- Discount cannot exceed total amount

ALTER TABLE Invoices
ADD CONSTRAINT CK_Invoices_DiscountLimit
CHECK (DiscountAmount <= TotalAmount);
GO



/*
============================================================
 10. Payments Check Constraints
============================================================
*/


ALTER TABLE Payments
ADD CONSTRAINT CK_Payments_Amount
CHECK (PaymentAmount > 0);
GO



/*
============================================================
 11. InventoryTransactions Check Constraints
============================================================
*/


-- Transaction Type:
-- 0 = Stock Addition
-- 1 = Stock Removal
-- 2 = Stock Adjustment

ALTER TABLE InventoryTransactions
ADD CONSTRAINT CK_InventoryTransactions_Type
CHECK (TransactionType IN (0,1,2));
GO


ALTER TABLE InventoryTransactions
ADD CONSTRAINT CK_InventoryTransactions_Quantity
CHECK (Quantity > 0);
GO



/*
============================================================
 12. TrainingSessions Check Constraints
============================================================
*/


-- Session Type:
-- 0 = Group Session
-- 1 = Personal Training

ALTER TABLE TrainingSessions
ADD CONSTRAINT CK_TrainingSessions_Type
CHECK (SessionType IN (0,1));
GO


ALTER TABLE TrainingSessions
ADD CONSTRAINT CK_TrainingSessions_Capacity
CHECK (Capacity > 0);
GO


-- End time must be after start time

ALTER TABLE TrainingSessions
ADD CONSTRAINT CK_TrainingSessions_TimeRange
CHECK (EndTime > StartTime);
GO



/*
============================================================
 13. TrainingSessionMembers Check Constraints
============================================================
*/


-- Status:
-- 0 = Cancelled
-- 1 = Confirmed
-- 2 = Attended

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT CK_TrainingSessionMembers_Status
CHECK (Status IN (0,1,2));
GO



/*
============================================================
 14. AuditLogs Check Constraints
============================================================
*/


-- Action Type:
-- 0 = Insert
-- 1 = Update
-- 2 = Delete
-- 3 = Login
-- 4 = Logout

ALTER TABLE AuditLogs
ADD CONSTRAINT CK_AuditLogs_ActionType
CHECK (ActionType IN (0,1,2,3,4));
GO
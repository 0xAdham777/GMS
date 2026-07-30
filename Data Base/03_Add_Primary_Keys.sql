/*
============================================================
 File Name: 03_Add_Primary_Keys.sql

 Project:
 Gym Management System

 Description:
 This script adds all Primary Keys to database tables.

 Important:
 - Tables must be created before running this script.
 - This stage only defines Primary Keys.
 - Foreign Keys and other constraints will be added later.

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
 1. Persons Primary Key
============================================================
*/

ALTER TABLE Persons
ADD CONSTRAINT PK_Persons
PRIMARY KEY (PersonID);
GO



/*
============================================================
 2. EmployeeRoles Primary Key
============================================================
*/

ALTER TABLE EmployeeRoles
ADD CONSTRAINT PK_EmployeeRoles
PRIMARY KEY (EmployeeRoleID);
GO



/*
============================================================
 3. Employees Primary Key
============================================================
*/

ALTER TABLE Employees
ADD CONSTRAINT PK_Employees
PRIMARY KEY (EmployeeID);
GO



/*
============================================================
 4. Members Primary Key
============================================================
*/

ALTER TABLE Members
ADD CONSTRAINT PK_Members
PRIMARY KEY (MemberID);
GO



/*
============================================================
 5. Users Primary Key
============================================================
*/

ALTER TABLE Users
ADD CONSTRAINT PK_Users
PRIMARY KEY (UserID);
GO



/*
============================================================
 6. Roles Primary Key
============================================================
*/

ALTER TABLE Roles
ADD CONSTRAINT PK_Roles
PRIMARY KEY (RoleID);
GO



/*
============================================================
 7. Permissions Primary Key
============================================================
*/

ALTER TABLE Permissions
ADD CONSTRAINT PK_Permissions
PRIMARY KEY (PermissionID);
GO



/*
============================================================
 8. UserRoles Primary Key
============================================================
*/

ALTER TABLE UserRoles
ADD CONSTRAINT PK_UserRoles
PRIMARY KEY (UserRoleID);
GO



/*
============================================================
 9. RolePermissions Primary Key
============================================================
*/

ALTER TABLE RolePermissions
ADD CONSTRAINT PK_RolePermissions
PRIMARY KEY (RolePermissionID);
GO



/*
============================================================
 10. UserPermissions Primary Key
============================================================
*/

ALTER TABLE UserPermissions
ADD CONSTRAINT PK_UserPermissions
PRIMARY KEY (UserPermissionID);
GO



/*
============================================================
 11. EmployeeSalaries Primary Key
============================================================
*/

ALTER TABLE EmployeeSalaries
ADD CONSTRAINT PK_EmployeeSalaries
PRIMARY KEY (EmployeeSalaryID);
GO



/*
============================================================
 12. SubscriptionPlans Primary Key
============================================================
*/

ALTER TABLE SubscriptionPlans
ADD CONSTRAINT PK_SubscriptionPlans
PRIMARY KEY (SubscriptionPlanID);
GO



/*
============================================================
 13. Subscriptions Primary Key
============================================================
*/

ALTER TABLE Subscriptions
ADD CONSTRAINT PK_Subscriptions
PRIMARY KEY (SubscriptionID);
GO



/*
============================================================
 14. Attendances Primary Key
============================================================
*/

ALTER TABLE Attendances
ADD CONSTRAINT PK_Attendances
PRIMARY KEY (AttendanceID);
GO



/*
============================================================
 15. ProductCategories Primary Key
============================================================
*/

ALTER TABLE ProductCategories
ADD CONSTRAINT PK_ProductCategories
PRIMARY KEY (ProductCategoryID);
GO



/*
============================================================
 16. Products Primary Key
============================================================
*/

ALTER TABLE Products
ADD CONSTRAINT PK_Products
PRIMARY KEY (ProductID);
GO



/*
============================================================
 17. Invoices Primary Key
============================================================
*/

ALTER TABLE Invoices
ADD CONSTRAINT PK_Invoices
PRIMARY KEY (InvoiceID);
GO



/*
============================================================
 18. InvoiceItems Primary Key
============================================================
*/

ALTER TABLE InvoiceItems
ADD CONSTRAINT PK_InvoiceItems
PRIMARY KEY (InvoiceItemID);
GO



/*
============================================================
 19. InvoiceSubscriptions Primary Key
============================================================
*/

ALTER TABLE InvoiceSubscriptions
ADD CONSTRAINT PK_InvoiceSubscriptions
PRIMARY KEY (InvoiceSubscriptionID);
GO



/*
============================================================
 20. Payments Primary Key
============================================================
*/

ALTER TABLE Payments
ADD CONSTRAINT PK_Payments
PRIMARY KEY (PaymentID);
GO



/*
============================================================
 21. InventoryTransactions Primary Key
============================================================
*/

ALTER TABLE InventoryTransactions
ADD CONSTRAINT PK_InventoryTransactions
PRIMARY KEY (InventoryTransactionID);
GO



/*
============================================================
 22. SpecializationTypes Primary Key
============================================================
*/

ALTER TABLE SpecializationTypes
ADD CONSTRAINT PK_SpecializationTypes
PRIMARY KEY (SpecializationTypeID);
GO



/*
============================================================
 23. Coaches Primary Key
============================================================
*/

ALTER TABLE Coaches
ADD CONSTRAINT PK_Coaches
PRIMARY KEY (CoachID);
GO



/*
============================================================
 24. CoachSpecializations Primary Key
============================================================
*/

ALTER TABLE CoachSpecializations
ADD CONSTRAINT PK_CoachSpecializations
PRIMARY KEY (CoachSpecializationID);
GO



/*
============================================================
 25. TrainingSessions Primary Key
============================================================
*/

ALTER TABLE TrainingSessions
ADD CONSTRAINT PK_TrainingSessions
PRIMARY KEY (TrainingSessionID);
GO



/*
============================================================
 26. TrainingSessionMembers Primary Key
============================================================
*/

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT PK_TrainingSessionMembers
PRIMARY KEY (TrainingSessionMemberID);
GO



/*
============================================================
 27. AuditLogs Primary Key
============================================================
*/

ALTER TABLE AuditLogs
ADD CONSTRAINT PK_AuditLogs
PRIMARY KEY (AuditLogID);
GO
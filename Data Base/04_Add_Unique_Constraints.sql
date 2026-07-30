/*
============================================================
 File Name: 04_Add_Unique_Constraints.sql

 Project:
 Gym Management System

 Description:
 This script adds all UNIQUE constraints.

 Purpose:
 Prevent duplicate values in columns that must be unique.

 Important:
 - Tables and Primary Keys must exist before running this file.
 - Foreign Keys and Check Constraints are added later.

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
 1. Persons Unique Constraints
============================================================
*/


-- Phone number must be unique
ALTER TABLE Persons
ADD CONSTRAINT UQ_Persons_PhoneNumber
UNIQUE (PhoneNumber);
GO


-- Email must be unique
ALTER TABLE Persons
ADD CONSTRAINT UQ_Persons_Email
UNIQUE (Email);
GO


-- National ID must be unique
ALTER TABLE Persons
ADD CONSTRAINT UQ_Persons_NationalID
UNIQUE (NationalID);
GO



/*
============================================================
 2. EmployeeRoles Unique Constraints
============================================================
*/

ALTER TABLE EmployeeRoles
ADD CONSTRAINT UQ_EmployeeRoles_RoleName
UNIQUE (RoleName);
GO



/*
============================================================
 3. Members Unique Constraints
============================================================
*/


-- Member code is unique
ALTER TABLE Members
ADD CONSTRAINT UQ_Members_MemberCode
UNIQUE (MemberCode);
GO


-- RFID tag cannot belong to two members
ALTER TABLE Members
ADD CONSTRAINT UQ_Members_RFIDTagCode
UNIQUE (RFIDTagCode);
GO



/*
============================================================
 4. Users Unique Constraints
============================================================
*/


ALTER TABLE Users
ADD CONSTRAINT UQ_Users_Username
UNIQUE (Username);
GO


-- One employee can have only one user account
ALTER TABLE Users
ADD CONSTRAINT UQ_Users_EmployeeID
UNIQUE (EmployeeID);
GO



/*
============================================================
 5. Roles Unique Constraints
============================================================
*/

ALTER TABLE Roles
ADD CONSTRAINT UQ_Roles_RoleName
UNIQUE (RoleName);
GO



/*
============================================================
 6. Permissions Unique Constraints
============================================================
*/

ALTER TABLE Permissions
ADD CONSTRAINT UQ_Permissions_PermissionName
UNIQUE (PermissionName);
GO



/*
============================================================
 7. UserRoles Composite Unique Constraint

 Prevent duplicate role assignment to same user.
============================================================
*/

ALTER TABLE UserRoles
ADD CONSTRAINT UQ_UserRoles_UserID_RoleID
UNIQUE (UserID, RoleID);
GO



/*
============================================================
 8. RolePermissions Composite Unique Constraint

 Prevent duplicate permission assignment to same role.
============================================================
*/

ALTER TABLE RolePermissions
ADD CONSTRAINT UQ_RolePermissions_RoleID_PermissionID
UNIQUE (RoleID, PermissionID);
GO



/*
============================================================
 9. UserPermissions Composite Unique Constraint

 Prevent duplicate direct permission assignment.
============================================================
*/

ALTER TABLE UserPermissions
ADD CONSTRAINT UQ_UserPermissions_UserID_PermissionID
UNIQUE (UserID, PermissionID);
GO



/*
============================================================
 10. ProductCategories Unique Constraints
============================================================
*/

ALTER TABLE ProductCategories
ADD CONSTRAINT UQ_ProductCategories_CategoryName
UNIQUE (CategoryName);
GO



/*
============================================================
 11. Products Unique Constraints
============================================================
*/

ALTER TABLE Products
ADD CONSTRAINT UQ_Products_ProductName
UNIQUE (ProductName);
GO



/*
============================================================
 12. SpecializationTypes Unique Constraints
============================================================
*/

ALTER TABLE SpecializationTypes
ADD CONSTRAINT UQ_SpecializationTypes_Name
UNIQUE (SpecializationName);
GO



/*
============================================================
 13. Coaches Unique Constraints

 One employee can only have one coach profile.
============================================================
*/

ALTER TABLE Coaches
ADD CONSTRAINT UQ_Coaches_EmployeeID
UNIQUE (EmployeeID);
GO



/*
============================================================
 14. CoachSpecializations Composite Unique

 Prevent duplicate specialization.
============================================================
*/

ALTER TABLE CoachSpecializations
ADD CONSTRAINT UQ_CoachSpecializations_CoachID_SpecializationTypeID
UNIQUE (CoachID, SpecializationTypeID);
GO



/*
============================================================
 15. TrainingSessionMembers Composite Unique

 A member cannot register twice in same session.
============================================================
*/

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT UQ_TrainingSessionMembers_SessionID_MemberID
UNIQUE (TrainingSessionID, MemberID);
GO
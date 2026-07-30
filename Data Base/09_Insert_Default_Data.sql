/*
============================================================
 File Name: 09_Insert_Default_Data.sql

 Project:
 Gym Management System

 Description:
 This script inserts the initial system data.

 Included:
 - Employee Roles
 - Application Roles
 - Permissions

 Important:
 This data is required for system initialization.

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
 1. EmployeeRoles
 Description:
 Defines job positions inside the gym.
============================================================
*/


INSERT INTO EmployeeRoles
(
    RoleName,
    Description
)
VALUES
(
    N'Manager',
    N'Employee responsible for managing the gym system and operations.'
),
(
    N'Receptionist',
    N'Employee responsible for members registration, subscriptions and invoices.'
),
(
    N'Accountant',
    N'Employee responsible for financial operations and payments.'
),
(
    N'Coach',
    N'Employee responsible for training sessions and members coaching.'
);

GO



/*
============================================================
 2. Roles
 Description:
 Application security roles.
============================================================
*/


INSERT INTO Roles
(
    RoleName,
    Description
)
VALUES
(
    N'Administrator',
    N'Full access to all system features.'
),
(
    N'Manager',
    N'Manages gym operations and reports.'
),
(
    N'Receptionist',
    N'Manages members, subscriptions and sales.'
),
(
    N'Accountant',
    N'Manages invoices and payments.'
),
(
    N'Coach',
    N'Manages training sessions and assigned members.'
);

GO



/*
============================================================
 3. Permissions
 Description:
 Defines actions allowed inside the system.
============================================================
*/


INSERT INTO Permissions
(
    PermissionName,
    Description
)
VALUES

(
    N'Add Member',
    N'Allows creating new member records.'
),

(
    N'Edit Member',
    N'Allows modifying member information.'
),

(
    N'Delete Member',
    N'Allows deleting member records.'
),

(
    N'View Members',
    N'Allows viewing member information.'
),


(
    N'Add Employee',
    N'Allows creating employee records.'
),

(
    N'Edit Employee',
    N'Allows modifying employee information.'
),

(
    N'Delete Employee',
    N'Allows deleting employee records.'
),


(
    N'Manage Subscriptions',
    N'Allows creating and managing member subscriptions.'
),


(
    N'View Attendance',
    N'Allows viewing member attendance history.'
),


(
    N'Manage Products',
    N'Allows adding, editing and managing products.'
),


(
    N'Manage Inventory',
    N'Allows managing stock transactions.'
),


(
    N'Create Invoice',
    N'Allows creating sales invoices.'
),


(
    N'Manage Payments',
    N'Allows recording and viewing payments.'
),


(
    N'Manage Coaches',
    N'Allows managing coaches and specializations.'
),


(
    N'Manage Training Sessions',
    N'Allows creating and managing training sessions.'
),


(
    N'View Reports',
    N'Allows accessing system reports.'
),


(
    N'Manage Users',
    N'Allows creating and managing user accounts.'
),


(
    N'Manage Roles',
    N'Allows assigning roles and permissions.'
),


(
    N'View Audit Logs',
    N'Allows viewing system activity logs.'
);

GO



/*
============================================================
 4. Assign Administrator Role Permissions

 Description:
 Administrator receives all permissions.
============================================================
*/


INSERT INTO RolePermissions
(
    RoleID,
    PermissionID
)
SELECT
    1,
    PermissionID
FROM Permissions;

GO



/*
============================================================
 5. Assign Basic Roles Permissions
============================================================
*/


-- Receptionist permissions

INSERT INTO RolePermissions
(
    RoleID,
    PermissionID
)
SELECT
    3,
    PermissionID
FROM Permissions
WHERE PermissionName IN
(
    N'Add Member',
    N'Edit Member',
    N'View Members',
    N'Manage Subscriptions',
    N'Create Invoice',
    N'Manage Payments',
    N'View Attendance'
);

GO



-- Accountant permissions

INSERT INTO RolePermissions
(
    RoleID,
    PermissionID
)
SELECT
    4,
    PermissionID
FROM Permissions
WHERE PermissionName IN
(
    N'Create Invoice',
    N'Manage Payments',
    N'View Reports'
);

GO



-- Coach permissions

INSERT INTO RolePermissions
(
    RoleID,
    PermissionID
)
SELECT
    5,
    PermissionID
FROM Permissions
WHERE PermissionName IN
(
    N'Manage Training Sessions',
    N'View Members'
);

GO



-- Manager permissions

INSERT INTO RolePermissions
(
    RoleID,
    PermissionID
)
SELECT
    2,
    PermissionID
FROM Permissions
WHERE PermissionName IN
(
    N'View Reports',
    N'Manage Products',
    N'Manage Inventory',
    N'Manage Coaches',
    N'Manage Training Sessions',
    N'Manage Subscriptions'
);

GO
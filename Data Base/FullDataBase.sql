/*
============================================================
 File Name: 01_Create_Database.sql

 Project:
 Gym Management System

 Description:
 This script creates the main database for the Gym Management
 System.

 This stage only creates the database.
 Tables, constraints, relationships and data will be added
 in the following stages.

 Database Name:
 GymManagementSystem

 Author:
 Database Design Team

 Version:
 1.0
============================================================
*/


-- Check if database already exists
IF NOT EXISTS
(
    SELECT name 
    FROM sys.databases 
    WHERE name = N'GymManagementSystem'
)
BEGIN

    CREATE DATABASE GymManagementSystem;

END
GO


-- Switch to the created database
USE GymManagementSystem;
GO

/*
============================================================
 File Name: 02_Create_Tables.sql

 Project:
 Gym Management System

 Description:
 This script creates all database tables.

 Important:
 - Only table structures are created in this stage.
 - No Primary Keys.
 - No Foreign Keys.
 - No Unique Constraints.
 - No Check Constraints.
 - No Default Constraints.

 These will be added in later stages.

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
 1. Persons
 Description:
 Stores all people in the system.
 A person can be a Member or Employee.
============================================================
*/

CREATE TABLE Persons
(
    PersonID INT IDENTITY(1,1),

    FirstName NVARCHAR(50) NOT NULL,

    LastName NVARCHAR(50) NOT NULL,

    PhoneNumber NVARCHAR(20) NOT NULL,

    Email NVARCHAR(100),

    NationalID NVARCHAR(30),

    DateOfBirth DATE,

    Gender TINYINT NOT NULL,

    PicturePath NVARCHAR(300)
);
GO



/*
============================================================
 2. EmployeeRoles
 Description:
 Stores employee job roles.
 Example:
 Manager, Receptionist, Coach
============================================================
*/

CREATE TABLE EmployeeRoles
(
    EmployeeRoleID INT IDENTITY(1,1),

    RoleName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 3. Employees
 Description:
 Stores system employees.
 Each employee is linked to a person.
============================================================
*/

CREATE TABLE Employees
(
    EmployeeID INT IDENTITY(1,1),

    PersonID INT NOT NULL,

    EmployeeRoleID INT NOT NULL,

    HireDate DATE NOT NULL,

    IsActive BIT NOT NULL
);
GO



/*
============================================================
 4. Members
 Description:
 Stores gym members.
 Each member is linked to a person.
============================================================
*/

CREATE TABLE Members
(
    MemberID INT IDENTITY(1,1),

    PersonID INT NOT NULL,

    MemberCode NVARCHAR(50) NOT NULL,

    RFIDTagCode NVARCHAR(100),

    JoinDate DATE NOT NULL,

    IsActive BIT NOT NULL
);
GO



/*
============================================================
 5. Users
 Description:
 Stores login accounts.
============================================================
*/

CREATE TABLE Users
(
    UserID INT IDENTITY(1,1),

    EmployeeID INT NOT NULL,

    Username NVARCHAR(50) NOT NULL,

    PasswordHash NVARCHAR(255) NOT NULL,

    IsActive BIT NOT NULL
);
GO



/*
============================================================
 6. Roles
 Description:
 Stores application roles.
============================================================
*/

CREATE TABLE Roles
(
    RoleID INT IDENTITY(1,1),

    RoleName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 7. Permissions
 Description:
 Stores system permissions.
============================================================
*/

CREATE TABLE Permissions
(
    PermissionID INT IDENTITY(1,1),

    PermissionName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 8. UserRoles
 Description:
 Many-to-many relationship between users and roles.
============================================================
*/

CREATE TABLE UserRoles
(
    UserRoleID INT IDENTITY(1,1),

    UserID INT NOT NULL,

    RoleID INT NOT NULL
);
GO



/*
============================================================
 9. RolePermissions
 Description:
 Many-to-many relationship between roles and permissions.
============================================================
*/

CREATE TABLE RolePermissions
(
    RolePermissionID INT IDENTITY(1,1),

    RoleID INT NOT NULL,

    PermissionID INT NOT NULL
);
GO



/*
============================================================
 10. UserPermissions
 Description:
 Direct permissions assigned to users.
============================================================
*/

CREATE TABLE UserPermissions
(
    UserPermissionID INT IDENTITY(1,1),

    UserID INT NOT NULL,

    PermissionID INT NOT NULL
);
GO



/*
============================================================
 11. EmployeeSalaries
============================================================
*/

CREATE TABLE EmployeeSalaries
(
    EmployeeSalaryID INT IDENTITY(1,1),

    EmployeeID INT NOT NULL,

    Salary DECIMAL(10,2) NOT NULL,

    StartDate DATE NOT NULL,

    EndDate DATE,

    CreatedByUserID INT NOT NULL
);
GO



/*
============================================================
 12. SubscriptionPlans
============================================================
*/

CREATE TABLE SubscriptionPlans
(
    SubscriptionPlanID INT IDENTITY(1,1),

    PlanName NVARCHAR(100) NOT NULL,

    DurationDays INT NOT NULL,

    NumberOfSessions INT NOT NULL,

    Price DECIMAL(10,2) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 13. Subscriptions
============================================================
*/

CREATE TABLE Subscriptions
(
    SubscriptionID INT IDENTITY(1,1),

    MemberID INT NOT NULL,

    SubscriptionPlanID INT NOT NULL,

    StartDate DATE NOT NULL,

    EndDate DATE NOT NULL,

    RemainingSessions INT NOT NULL,

    Status TINYINT NOT NULL
);
GO



/*
============================================================
 14. Attendances
============================================================
*/

CREATE TABLE Attendances
(
    AttendanceID INT IDENTITY(1,1),

    MemberID INT NOT NULL,

    AttendanceDate DATETIME2 NOT NULL,

    AttendanceMethod TINYINT NOT NULL
);
GO



/*
============================================================
 15. ProductCategories
============================================================
*/

CREATE TABLE ProductCategories
(
    ProductCategoryID INT IDENTITY(1,1),

    CategoryName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 16. Products
============================================================
*/

CREATE TABLE Products
(
    ProductID INT IDENTITY(1,1),

    ProductCategoryID INT NOT NULL,

    ProductName NVARCHAR(100) NOT NULL,

    PurchasePrice DECIMAL(10,2) NOT NULL,

    SellingPrice DECIMAL(10,2) NOT NULL,

    QuantityInStock INT NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 17. Invoices
============================================================
*/

CREATE TABLE Invoices
(
    InvoiceID INT IDENTITY(1,1),

    PersonID INT,

    CreatedByUserID INT NOT NULL,

    InvoiceDate DATETIME2 NOT NULL,

    TotalAmount DECIMAL(10,2) NOT NULL,

    DiscountAmount DECIMAL(10,2) NOT NULL
);
GO



/*
============================================================
 18. InvoiceItems
============================================================
*/

CREATE TABLE InvoiceItems
(
    InvoiceItemID INT IDENTITY(1,1),

    InvoiceID INT NOT NULL,

    ProductID INT NOT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(10,2) NOT NULL
);
GO



/*
============================================================
 19. InvoiceSubscriptions
============================================================
*/

CREATE TABLE InvoiceSubscriptions
(
    InvoiceSubscriptionID INT IDENTITY(1,1),

    InvoiceID INT NOT NULL,

    SubscriptionPlanID INT NOT NULL,

    Quantity INT NOT NULL,

    UnitPrice DECIMAL(10,2) NOT NULL
);
GO



/*
============================================================
 20. Payments
============================================================
*/

CREATE TABLE Payments
(
    PaymentID INT IDENTITY(1,1),

    InvoiceID INT NOT NULL,

    PaymentAmount DECIMAL(10,2) NOT NULL,

    PaymentDate DATETIME2 NOT NULL
);
GO



/*
============================================================
 21. InventoryTransactions
============================================================
*/

CREATE TABLE InventoryTransactions
(
    InventoryTransactionID INT IDENTITY(1,1),

    ProductID INT NOT NULL,

    TransactionType TINYINT NOT NULL,

    Quantity INT NOT NULL,

    TransactionDate DATETIME2 NOT NULL,

    CreatedByUserID INT NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 22. SpecializationTypes
============================================================
*/

CREATE TABLE SpecializationTypes
(
    SpecializationTypeID INT IDENTITY(1,1),

    SpecializationName NVARCHAR(100) NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 23. Coaches
============================================================
*/

CREATE TABLE Coaches
(
    CoachID INT IDENTITY(1,1),

    EmployeeID INT NOT NULL,

    Bio NVARCHAR(500)
);
GO



/*
============================================================
 24. CoachSpecializations
============================================================
*/

CREATE TABLE CoachSpecializations
(
    CoachSpecializationID INT IDENTITY(1,1),

    CoachID INT NOT NULL,

    SpecializationTypeID INT NOT NULL
);
GO



/*
============================================================
 25. TrainingSessions
============================================================
*/

CREATE TABLE TrainingSessions
(
    TrainingSessionID INT IDENTITY(1,1),

    CoachID INT NOT NULL,

    SessionType TINYINT NOT NULL,

    SessionName NVARCHAR(100) NOT NULL,

    SessionDate DATE NOT NULL,

    StartTime TIME NOT NULL,

    EndTime TIME NOT NULL,

    Capacity INT NOT NULL,

    Description NVARCHAR(300)
);
GO



/*
============================================================
 26. TrainingSessionMembers
============================================================
*/

CREATE TABLE TrainingSessionMembers
(
    TrainingSessionMemberID INT IDENTITY(1,1),

    TrainingSessionID INT NOT NULL,

    MemberID INT NOT NULL,

    JoinDate DATETIME2 NOT NULL,

    Status TINYINT NOT NULL
);
GO



/*
============================================================
 27. AuditLogs
============================================================
*/

CREATE TABLE AuditLogs
(
    AuditLogID INT IDENTITY(1,1),

    UserID INT NOT NULL,

    ActionType TINYINT NOT NULL,

    TableName NVARCHAR(100) NOT NULL,

    RecordID INT NOT NULL,

    ActionDate DATETIME2 NOT NULL,

    Description NVARCHAR(500)
);
GO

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

/*
============================================================
 File Name: 06_Add_Foreign_Keys.sql

 Project:
 Gym Management System

 Description:
 This script creates all Foreign Key relationships.

 Important Rules:
 - No ON DELETE CASCADE is used.
 - No automatic deletion of related records.
 - Delete behavior is controlled by Business Layer.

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
 1. Employees → Persons
============================================================
*/

ALTER TABLE Employees
ADD CONSTRAINT FK_Employees_Persons
FOREIGN KEY (PersonID)
REFERENCES Persons(PersonID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 2. Employees → EmployeeRoles
============================================================
*/

ALTER TABLE Employees
ADD CONSTRAINT FK_Employees_EmployeeRoles
FOREIGN KEY (EmployeeRoleID)
REFERENCES EmployeeRoles(EmployeeRoleID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 3. Members → Persons
============================================================
*/

ALTER TABLE Members
ADD CONSTRAINT FK_Members_Persons
FOREIGN KEY (PersonID)
REFERENCES Persons(PersonID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 4. Users → Employees
============================================================
*/

ALTER TABLE Users
ADD CONSTRAINT FK_Users_Employees
FOREIGN KEY (EmployeeID)
REFERENCES Employees(EmployeeID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 5. UserRoles → Users
============================================================
*/

ALTER TABLE UserRoles
ADD CONSTRAINT FK_UserRoles_Users
FOREIGN KEY (UserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 6. UserRoles → Roles
============================================================
*/

ALTER TABLE UserRoles
ADD CONSTRAINT FK_UserRoles_Roles
FOREIGN KEY (RoleID)
REFERENCES Roles(RoleID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 7. RolePermissions → Roles
============================================================
*/

ALTER TABLE RolePermissions
ADD CONSTRAINT FK_RolePermissions_Roles
FOREIGN KEY (RoleID)
REFERENCES Roles(RoleID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 8. RolePermissions → Permissions
============================================================
*/

ALTER TABLE RolePermissions
ADD CONSTRAINT FK_RolePermissions_Permissions
FOREIGN KEY (PermissionID)
REFERENCES Permissions(PermissionID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 9. UserPermissions → Users
============================================================
*/

ALTER TABLE UserPermissions
ADD CONSTRAINT FK_UserPermissions_Users
FOREIGN KEY (UserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 10. UserPermissions → Permissions
============================================================
*/

ALTER TABLE UserPermissions
ADD CONSTRAINT FK_UserPermissions_Permissions
FOREIGN KEY (PermissionID)
REFERENCES Permissions(PermissionID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 11. EmployeeSalaries → Employees
============================================================
*/

ALTER TABLE EmployeeSalaries
ADD CONSTRAINT FK_EmployeeSalaries_Employees
FOREIGN KEY (EmployeeID)
REFERENCES Employees(EmployeeID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 12. EmployeeSalaries → Users
============================================================
*/

ALTER TABLE EmployeeSalaries
ADD CONSTRAINT FK_EmployeeSalaries_Users
FOREIGN KEY (CreatedByUserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 13. Subscriptions → Members
============================================================
*/

ALTER TABLE Subscriptions
ADD CONSTRAINT FK_Subscriptions_Members
FOREIGN KEY (MemberID)
REFERENCES Members(MemberID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 14. Subscriptions → SubscriptionPlans
============================================================
*/

ALTER TABLE Subscriptions
ADD CONSTRAINT FK_Subscriptions_SubscriptionPlans
FOREIGN KEY (SubscriptionPlanID)
REFERENCES SubscriptionPlans(SubscriptionPlanID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 15. Attendances → Members
============================================================
*/

ALTER TABLE Attendances
ADD CONSTRAINT FK_Attendances_Members
FOREIGN KEY (MemberID)
REFERENCES Members(MemberID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 16. Products → ProductCategories
============================================================
*/

ALTER TABLE Products
ADD CONSTRAINT FK_Products_ProductCategories
FOREIGN KEY (ProductCategoryID)
REFERENCES ProductCategories(ProductCategoryID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 17. Invoices → Persons
============================================================
*/

ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_Persons
FOREIGN KEY (PersonID)
REFERENCES Persons(PersonID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 18. Invoices → Users
============================================================
*/

ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_Users
FOREIGN KEY (CreatedByUserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 19. InvoiceItems → Invoices
============================================================
*/

ALTER TABLE InvoiceItems
ADD CONSTRAINT FK_InvoiceItems_Invoices
FOREIGN KEY (InvoiceID)
REFERENCES Invoices(InvoiceID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 20. InvoiceItems → Products
============================================================
*/

ALTER TABLE InvoiceItems
ADD CONSTRAINT FK_InvoiceItems_Products
FOREIGN KEY (ProductID)
REFERENCES Products(ProductID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 21. InvoiceSubscriptions → Invoices
============================================================
*/

ALTER TABLE InvoiceSubscriptions
ADD CONSTRAINT FK_InvoiceSubscriptions_Invoices
FOREIGN KEY (InvoiceID)
REFERENCES Invoices(InvoiceID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 22. InvoiceSubscriptions → SubscriptionPlans
============================================================
*/

ALTER TABLE InvoiceSubscriptions
ADD CONSTRAINT FK_InvoiceSubscriptions_SubscriptionPlans
FOREIGN KEY (SubscriptionPlanID)
REFERENCES SubscriptionPlans(SubscriptionPlanID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 23. Payments → Invoices
============================================================
*/

ALTER TABLE Payments
ADD CONSTRAINT FK_Payments_Invoices
FOREIGN KEY (InvoiceID)
REFERENCES Invoices(InvoiceID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 24. InventoryTransactions → Products
============================================================
*/

ALTER TABLE InventoryTransactions
ADD CONSTRAINT FK_InventoryTransactions_Products
FOREIGN KEY (ProductID)
REFERENCES Products(ProductID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 25. InventoryTransactions → Users
============================================================
*/

ALTER TABLE InventoryTransactions
ADD CONSTRAINT FK_InventoryTransactions_Users
FOREIGN KEY (CreatedByUserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 26. Coaches → Employees
============================================================
*/

ALTER TABLE Coaches
ADD CONSTRAINT FK_Coaches_Employees
FOREIGN KEY (EmployeeID)
REFERENCES Employees(EmployeeID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 27. CoachSpecializations → Coaches
============================================================
*/

ALTER TABLE CoachSpecializations
ADD CONSTRAINT FK_CoachSpecializations_Coaches
FOREIGN KEY (CoachID)
REFERENCES Coaches(CoachID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 28. CoachSpecializations → SpecializationTypes
============================================================
*/

ALTER TABLE CoachSpecializations
ADD CONSTRAINT FK_CoachSpecializations_SpecializationTypes
FOREIGN KEY (SpecializationTypeID)
REFERENCES SpecializationTypes(SpecializationTypeID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 29. TrainingSessions → Coaches
============================================================
*/

ALTER TABLE TrainingSessions
ADD CONSTRAINT FK_TrainingSessions_Coaches
FOREIGN KEY (CoachID)
REFERENCES Coaches(CoachID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 30. TrainingSessionMembers → TrainingSessions
============================================================
*/

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT FK_TrainingSessionMembers_TrainingSessions
FOREIGN KEY (TrainingSessionID)
REFERENCES TrainingSessions(TrainingSessionID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 31. TrainingSessionMembers → Members
============================================================
*/

ALTER TABLE TrainingSessionMembers
ADD CONSTRAINT FK_TrainingSessionMembers_Members
FOREIGN KEY (MemberID)
REFERENCES Members(MemberID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO



/*
============================================================
 32. AuditLogs → Users
============================================================
*/

ALTER TABLE AuditLogs
ADD CONSTRAINT FK_AuditLogs_Users
FOREIGN KEY (UserID)
REFERENCES Users(UserID)
ON DELETE NO ACTION
ON UPDATE NO ACTION;
GO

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



/*
============================================================
 File Name: 08_Add_Descriptions.sql

 Project:
 Gym Management System

 Description:
 This script adds documentation descriptions to tables
 and columns using SQL Server Extended Properties.

 Purpose:
 Make the database self-documented.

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
 PERSONS TABLE DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all persons in the system.
A person can be a Member or an Employee.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Persons';
GO



EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'Unique identifier of the person.',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Persons',
@level2type = N'COLUMN',
@level2name = N'PersonID';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'First name of the person.',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Persons',
@level2type = N'COLUMN',
@level2name = N'FirstName';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'Last name of the person.',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Persons',
@level2type = N'COLUMN',
@level2name = N'LastName';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Gender of the person.

Values:
0 = Male
1 = Female
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Persons',
@level2type = N'COLUMN',
@level2name = N'Gender';
GO



/*
============================================================
 EMPLOYEES TABLE DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all employees working in the gym.
Each employee is linked to a person.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Employees';
GO



/*
============================================================
 MEMBERS TABLE DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all gym members.
Each member is linked to a person.
RFIDTagCode is used for turnstile access.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Members';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Unique code assigned to the member.

Example:
MEM-00001
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Members',
@level2type = N'COLUMN',
@level2name = N'MemberCode';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
RFID card identifier used to open gym turnstile.

Must be unique for every member.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Members',
@level2type = N'COLUMN',
@level2name = N'RFIDTagCode';
GO



/*
============================================================
 SUBSCRIPTIONS TABLE DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores member subscription records.

Status values:
0 = Expired
1 = Active
2 = Last Day

Status can also be calculated from dates.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Subscriptions';
GO


EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Number of remaining allowed sessions in this subscription.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Subscriptions',
@level2type = N'COLUMN',
@level2name = N'RemainingSessions';
GO



EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Subscription status.

Values:
0 = Expired
1 = Active
2 = Last Day
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Subscriptions',
@level2type = N'COLUMN',
@level2name = N'Status';
GO



/*
============================================================
 INVOICES TABLE DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all sales invoices.
Invoices can contain products or subscriptions.
Customer can be a registered person or external customer.
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'Invoices';
GO



/*
============================================================
 INVENTORY TRANSACTIONS DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all product stock movements.

TransactionType values:
0 = Stock Addition
1 = Stock Removal
2 = Stock Adjustment
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'InventoryTransactions';
GO



/*
============================================================
 TRAINING SESSIONS DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores gym training sessions.

SessionType values:
0 = Group Session
1 = Personal Training
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'TrainingSessions';
GO



/*
============================================================
 TRAINING SESSION MEMBERS DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores members registered in training sessions.

Status values:
0 = Cancelled
1 = Confirmed
2 = Attended
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'TrainingSessionMembers';
GO



/*
============================================================
 AUDIT LOGS DESCRIPTION
============================================================
*/

EXEC sys.sp_addextendedproperty
@name = N'MS_Description',
@value = N'
Stores all important user actions in the system.

ActionType values:
0 = Insert
1 = Update
2 = Delete
3 = Login
4 = Logout
',
@level0type = N'SCHEMA',
@level0name = N'dbo',
@level1type = N'TABLE',
@level1name = N'AuditLogs';
GO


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
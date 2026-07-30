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
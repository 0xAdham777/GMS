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
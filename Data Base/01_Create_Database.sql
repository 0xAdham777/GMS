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
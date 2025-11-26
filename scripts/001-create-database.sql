-- Create E-Commerce Database
-- Run this script first to create the database

-- Create database (if not exists)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ShopEaseDB')
BEGIN
    CREATE DATABASE ShopEaseDB;
END
GO

USE ShopEaseDB;
GO

PRINT 'Database ShopEaseDB created successfully!';

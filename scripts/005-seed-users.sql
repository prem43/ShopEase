-- Seed Users Data
-- Note: Passwords are hashed using BCrypt. Default password for all users is "Password123!"
USE ShopEaseDB;
GO

SET IDENTITY_INSERT Users ON;

INSERT INTO Users (Id, Email, PasswordHash, FirstName, LastName, Phone, Role, IsActive, EmailVerified)
VALUES
-- Admin User (Password: Admin123!)
(1, 'admin@shopease.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Admin', 'User', '+1-555-0100', 'Admin', 1, 1),

-- Regular Customers (Password: Password123!)
(2, 'john.doe@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'John', 'Doe', '+1-555-0101', 'Customer', 1, 1),
(3, 'jane.smith@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Jane', 'Smith', '+1-555-0102', 'Customer', 1, 1),
(4, 'mike.johnson@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Mike', 'Johnson', '+1-555-0103', 'Customer', 1, 1),
(5, 'sarah.williams@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Sarah', 'Williams', '+1-555-0104', 'Customer', 1, 1),
(6, 'david.brown@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'David', 'Brown', '+1-555-0105', 'Customer', 1, 0),
(7, 'emily.davis@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Emily', 'Davis', '+1-555-0106', 'Customer', 1, 1),
(8, 'chris.wilson@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Chris', 'Wilson', '+1-555-0107', 'Customer', 1, 1),
(9, 'lisa.anderson@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Lisa', 'Anderson', '+1-555-0108', 'Customer', 1, 1),
(10, 'robert.taylor@email.com', '$2a$11$rBNdJGDBJMHpvPbKZf.Hn.bnQHBmAUnaAfhON6h5jKHxWxhxHZXPi', 'Robert', 'Taylor', '+1-555-0109', 'Customer', 1, 1);

SET IDENTITY_INSERT Users OFF;
GO

-- Insert Addresses for Users
INSERT INTO Addresses (UserId, AddressType, FirstName, LastName, Address1, Address2, City, State, ZipCode, Country, Phone, IsDefault)
VALUES
(2, 'Shipping', 'John', 'Doe', '123 Main Street', 'Apt 4B', 'New York', 'NY', '10001', 'USA', '+1-555-0101', 1),
(2, 'Billing', 'John', 'Doe', '123 Main Street', 'Apt 4B', 'New York', 'NY', '10001', 'USA', '+1-555-0101', 1),
(3, 'Shipping', 'Jane', 'Smith', '456 Oak Avenue', NULL, 'Los Angeles', 'CA', '90001', 'USA', '+1-555-0102', 1),
(4, 'Shipping', 'Mike', 'Johnson', '789 Pine Road', 'Suite 100', 'Chicago', 'IL', '60601', 'USA', '+1-555-0103', 1),
(5, 'Shipping', 'Sarah', 'Williams', '321 Elm Street', NULL, 'Houston', 'TX', '77001', 'USA', '+1-555-0104', 1),
(7, 'Shipping', 'Emily', 'Davis', '654 Maple Drive', 'Unit 5', 'Phoenix', 'AZ', '85001', 'USA', '+1-555-0106', 1),
(8, 'Shipping', 'Chris', 'Wilson', '987 Cedar Lane', NULL, 'Philadelphia', 'PA', '19101', 'USA', '+1-555-0107', 1),
(9, 'Shipping', 'Lisa', 'Anderson', '147 Birch Court', 'Apt 12', 'San Antonio', 'TX', '78201', 'USA', '+1-555-0108', 1),
(10, 'Shipping', 'Robert', 'Taylor', '258 Walnut Way', NULL, 'San Diego', 'CA', '92101', 'USA', '+1-555-0109', 1);

PRINT 'Users and addresses seeded successfully!';

-- Seed Orders Data
USE ShopEaseDB;
GO

SET IDENTITY_INSERT Orders ON;

INSERT INTO Orders (Id, OrderNumber, UserId, Status, Subtotal, Tax, Shipping, Discount, Total, PaymentMethod, PaymentStatus,
    ShippingFirstName, ShippingLastName, ShippingAddress1, ShippingAddress2, ShippingCity, ShippingState, ShippingZipCode, ShippingCountry, ShippingPhone,
    BillingFirstName, BillingLastName, BillingAddress1, BillingAddress2, BillingCity, BillingState, BillingZipCode, BillingCountry, BillingPhone,
    CreatedAt)
VALUES
(1, 'ORD-2024-0001', 2, 'Delivered', 1548.00, 123.84, 0, 0, 1671.84, 'card', 'Paid',
    'John', 'Doe', '123 Main Street', 'Apt 4B', 'New York', 'NY', '10001', 'USA', '+1-555-0101',
    'John', 'Doe', '123 Main Street', 'Apt 4B', 'New York', 'NY', '10001', 'USA', '+1-555-0101',
    DATEADD(DAY, -30, GETUTCDATE())),

(2, 'ORD-2024-0002', 3, 'Delivered', 448.00, 35.84, 0, 0, 483.84, 'card', 'Paid',
    'Jane', 'Smith', '456 Oak Avenue', NULL, 'Los Angeles', 'CA', '90001', 'USA', '+1-555-0102',
    'Jane', 'Smith', '456 Oak Avenue', NULL, 'Los Angeles', 'CA', '90001', 'USA', '+1-555-0102',
    DATEADD(DAY, -25, GETUTCDATE())),

(3, 'ORD-2024-0003', 4, 'Shipped', 899.00, 71.92, 0, 0, 970.92, 'card', 'Paid',
    'Mike', 'Johnson', '789 Pine Road', 'Suite 100', 'Chicago', 'IL', '60601', 'USA', '+1-555-0103',
    'Mike', 'Johnson', '789 Pine Road', 'Suite 100', 'Chicago', 'IL', '60601', 'USA', '+1-555-0103',
    DATEADD(DAY, -5, GETUTCDATE())),

(4, 'ORD-2024-0004', 5, 'Processing', 1998.00, 159.84, 0, 0, 2157.84, 'card', 'Paid',
    'Sarah', 'Williams', '321 Elm Street', NULL, 'Houston', 'TX', '77001', 'USA', '+1-555-0104',
    'Sarah', 'Williams', '321 Elm Street', NULL, 'Houston', 'TX', '77001', 'USA', '+1-555-0104',
    DATEADD(DAY, -2, GETUTCDATE())),

(5, 'ORD-2024-0005', 7, 'Pending', 347.00, 27.76, 9.99, 0, 384.75, 'bank', 'Pending',
    'Emily', 'Davis', '654 Maple Drive', 'Unit 5', 'Phoenix', 'AZ', '85001', 'USA', '+1-555-0106',
    'Emily', 'Davis', '654 Maple Drive', 'Unit 5', 'Phoenix', 'AZ', '85001', 'USA', '+1-555-0106',
    DATEADD(DAY, -1, GETUTCDATE()));

SET IDENTITY_INSERT Orders OFF;
GO

-- Insert Order Items
INSERT INTO OrderItems (OrderId, ProductId, ProductName, ProductSKU, Price, Quantity, ImageUrl)
VALUES
-- Order 1 Items
(1, 1, 'iPhone 15 Pro Max', 'ELEC-IPH15PM', 1199.00, 1, 'https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=400'),
(1, 4, 'Sony WH-1000XM5 Headphones', 'ELEC-SNYWH5', 349.00, 1, 'https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?w=400'),

-- Order 2 Items
(2, 9, 'Classic Leather Jacket', 'FASH-CLJ001', 299.00, 1, 'https://images.unsplash.com/photo-1551028719-00167b16eac5?w=400'),
(2, 12, 'Running Sneakers Pro', 'FASH-RSP001', 149.00, 1, 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400'),

-- Order 3 Items
(3, 24, 'Mountain Bike Pro', 'SPRT-MBP001', 899.00, 1, 'https://images.unsplash.com/photo-1576435728678-68d0fbf94e91?w=400'),

-- Order 4 Items
(4, 15, 'Modern Sectional Sofa', 'HOME-MSS001', 1299.00, 1, 'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=400'),
(4, 16, 'Memory Foam Mattress Queen', 'HOME-MFM001', 699.00, 1, 'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=400'),

-- Order 5 Items
(5, 27, 'Luxury Skincare Set', 'BEAU-LSS001', 149.00, 1, 'https://images.unsplash.com/photo-1556228720-195a672e8a03?w=400'),
(5, 21, 'Professional Yoga Mat', 'SPRT-PYM001', 49.00, 2, 'https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400'),
(5, 29, 'Organic Essential Oils Set', 'BEAU-EOS001', 39.00, 2, 'https://images.unsplash.com/photo-1608571423902-eed4a5ad8108?w=400');

PRINT 'Orders and order items seeded successfully!';

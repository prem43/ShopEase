-- Seed Products Data
USE ShopEaseDB;
GO

-- Insert Products
SET IDENTITY_INSERT Products ON;

-- Electronics Products
INSERT INTO Products (Id, Name, Description, Price, OriginalPrice, Stock, SKU, ImageUrl, CategoryId, Rating, ReviewCount, IsFeatured, IsActive)
VALUES
(1, 'iPhone 15 Pro Max', 'The most powerful iPhone ever with A17 Pro chip, titanium design, and advanced camera system. Features a 6.7-inch Super Retina XDR display with ProMotion technology.', 1199.00, 1299.00, 50, 'ELEC-IPH15PM', 'https://images.unsplash.com/photo-1695048133142-1a20484d2569?w=400', 1, 4.8, 256, 1, 1),
(2, 'Samsung Galaxy S24 Ultra', 'Premium Android smartphone with S Pen, 200MP camera, and Galaxy AI features. Titanium frame with 6.8-inch Dynamic AMOLED display.', 1099.00, 1199.00, 45, 'ELEC-SGS24U', 'https://images.unsplash.com/photo-1610945265064-0e34e5519bbf?w=400', 1, 4.7, 189, 1, 1),
(3, 'MacBook Pro 16" M3 Max', 'Professional laptop with M3 Max chip, 36GB unified memory, and stunning Liquid Retina XDR display. Up to 22 hours of battery life.', 3499.00, NULL, 25, 'ELEC-MBP16M3', 'https://images.unsplash.com/photo-1517336714731-489689fd1ca8?w=400', 1, 4.9, 142, 1, 1),
(4, 'Sony WH-1000XM5 Headphones', 'Industry-leading noise cancellation with exceptional sound quality. 30-hour battery life and multipoint connection.', 349.00, 399.00, 100, 'ELEC-SNYWH5', 'https://images.unsplash.com/photo-1618366712010-f4ae9c647dcb?w=400', 1, 4.8, 523, 1, 1),
(5, 'iPad Pro 12.9" M2', 'Powerful tablet with M2 chip, Liquid Retina XDR display, and Apple Pencil support. Perfect for creative professionals.', 1099.00, 1199.00, 35, 'ELEC-IPDP12', 'https://images.unsplash.com/photo-1544244015-0df4b3ffc6b0?w=400', 1, 4.7, 198, 0, 1),
(6, 'Dell XPS 15 Laptop', 'Premium Windows laptop with 13th Gen Intel Core i7, NVIDIA RTX 4060, and stunning 3.5K OLED display.', 1799.00, 1999.00, 30, 'ELEC-DXPS15', 'https://images.unsplash.com/photo-1593642632559-0c6d3fc62b89?w=400', 1, 4.6, 167, 0, 1),
(7, 'Apple Watch Series 9', 'Advanced health and fitness tracking with new S9 chip. Features blood oxygen monitoring and ECG capabilities.', 399.00, 449.00, 80, 'ELEC-AWS9', 'https://images.unsplash.com/photo-1546868871-7041f2a55e12?w=400', 1, 4.7, 312, 1, 1),
(8, 'AirPods Pro 2nd Gen', 'Active noise cancellation with Adaptive Transparency. Personalized Spatial Audio and up to 6 hours of listening time.', 249.00, NULL, 150, 'ELEC-APP2', 'https://images.unsplash.com/photo-1600294037681-c80b4cb5b434?w=400', 1, 4.8, 445, 0, 1),

-- Fashion Products
(9, 'Classic Leather Jacket', 'Premium genuine leather jacket with quilted lining. Timeless design that never goes out of style.', 299.00, 399.00, 40, 'FASH-CLJ001', 'https://images.unsplash.com/photo-1551028719-00167b16eac5?w=400', 2, 4.6, 89, 1, 1),
(10, 'Designer Denim Jeans', 'High-quality stretch denim with perfect fit. Available in multiple washes and sizes.', 89.00, 129.00, 200, 'FASH-DDJ001', 'https://images.unsplash.com/photo-1542272604-787c3835535d?w=400', 2, 4.5, 234, 0, 1),
(11, 'Cashmere Sweater', 'Luxuriously soft 100% cashmere sweater. Perfect for layering or wearing alone.', 199.00, 249.00, 60, 'FASH-CSW001', 'https://images.unsplash.com/photo-1434389677669-e08b4cac3105?w=400', 2, 4.7, 156, 1, 1),
(12, 'Running Sneakers Pro', 'Lightweight performance running shoes with responsive cushioning and breathable mesh upper.', 149.00, 179.00, 120, 'FASH-RSP001', 'https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400', 2, 4.8, 378, 1, 1),
(13, 'Silk Evening Dress', 'Elegant silk dress perfect for special occasions. Features a flattering A-line silhouette.', 349.00, 449.00, 25, 'FASH-SED001', 'https://images.unsplash.com/photo-1595777457583-95e059d581b8?w=400', 2, 4.9, 67, 0, 1),
(14, 'Wool Blend Coat', 'Classic wool blend coat with modern tailoring. Warm and stylish for cold weather.', 279.00, 349.00, 45, 'FASH-WBC001', 'https://images.unsplash.com/photo-1539533018447-63fcce2678e3?w=400', 2, 4.6, 123, 0, 1),

-- Home & Living Products
(15, 'Modern Sectional Sofa', 'L-shaped sectional sofa with premium fabric upholstery. Includes reversible chaise and USB charging ports.', 1299.00, 1599.00, 15, 'HOME-MSS001', 'https://images.unsplash.com/photo-1555041469-a586c61ea9bc?w=400', 3, 4.7, 89, 1, 1),
(16, 'Memory Foam Mattress Queen', 'Premium memory foam mattress with cooling gel technology. 10-year warranty included.', 699.00, 899.00, 30, 'HOME-MFM001', 'https://images.unsplash.com/photo-1505693416388-ac5ce068fe85?w=400', 3, 4.8, 234, 1, 1),
(17, 'Smart LED Floor Lamp', 'WiFi-enabled floor lamp with adjustable color temperature and brightness. Works with Alexa and Google Home.', 129.00, 159.00, 75, 'HOME-SFL001', 'https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400', 3, 4.5, 167, 0, 1),
(18, 'Ceramic Dinnerware Set', '16-piece dinnerware set in elegant matte finish. Microwave and dishwasher safe.', 89.00, 119.00, 50, 'HOME-CDS001', 'https://images.unsplash.com/photo-1603199506016-b9a594b593c0?w=400', 3, 4.6, 198, 0, 1),
(19, 'Luxury Bedding Set King', 'Egyptian cotton 1000 thread count bedding set. Includes duvet cover, fitted sheet, and pillowcases.', 249.00, 329.00, 40, 'HOME-LBS001', 'https://images.unsplash.com/photo-1522771739844-6a9f6d5f14af?w=400', 3, 4.9, 145, 1, 1),
(20, 'Indoor Plant Collection', 'Set of 3 low-maintenance indoor plants in decorative ceramic pots. Perfect for home or office.', 79.00, 99.00, 60, 'HOME-IPC001', 'https://images.unsplash.com/photo-1459411552884-841db9b3cc2a?w=400', 3, 4.4, 89, 0, 1),

-- Sports & Outdoors Products
(21, 'Professional Yoga Mat', 'Extra thick eco-friendly yoga mat with alignment lines. Non-slip surface and carrying strap included.', 49.00, 69.00, 150, 'SPRT-PYM001', 'https://images.unsplash.com/photo-1601925260368-ae2f83cf8b7f?w=400', 4, 4.7, 312, 1, 1),
(22, 'Adjustable Dumbbell Set', 'Space-saving adjustable dumbbells from 5-52.5 lbs. Quick-change weight system.', 349.00, 449.00, 35, 'SPRT-ADS001', 'https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=400', 4, 4.8, 178, 1, 1),
(23, 'Camping Tent 4-Person', 'Waterproof dome tent with easy setup. Includes rainfly and gear loft.', 199.00, 249.00, 45, 'SPRT-CT4001', 'https://images.unsplash.com/photo-1504280390367-361c6d9f38f4?w=400', 4, 4.6, 134, 0, 1),
(24, 'Mountain Bike Pro', 'Full suspension mountain bike with 29" wheels and hydraulic disc brakes. Shimano 21-speed.', 899.00, 1099.00, 20, 'SPRT-MBP001', 'https://images.unsplash.com/photo-1576435728678-68d0fbf94e91?w=400', 4, 4.7, 89, 1, 1),
(25, 'Golf Club Set Complete', 'Complete 14-piece golf club set with bag. Includes driver, woods, irons, and putter.', 599.00, 799.00, 25, 'SPRT-GCS001', 'https://images.unsplash.com/photo-1535131749006-b7f58c99034b?w=400', 4, 4.5, 67, 0, 1),
(26, 'Fitness Tracker Watch', 'Advanced fitness tracker with heart rate monitoring, GPS, and 7-day battery life.', 129.00, 159.00, 100, 'SPRT-FTW001', 'https://images.unsplash.com/photo-1575311373937-040b8e1fd5b6?w=400', 4, 4.6, 256, 0, 1),

-- Beauty & Health Products
(27, 'Luxury Skincare Set', 'Complete skincare routine with cleanser, toner, serum, and moisturizer. For all skin types.', 149.00, 199.00, 80, 'BEAU-LSS001', 'https://images.unsplash.com/photo-1556228720-195a672e8a03?w=400', 5, 4.8, 234, 1, 1),
(28, 'Professional Hair Dryer', 'Ionic technology hair dryer with multiple heat settings. Includes diffuser and concentrator.', 89.00, 129.00, 60, 'BEAU-PHD001', 'https://images.unsplash.com/photo-1522338140262-f46f5913618a?w=400', 5, 4.7, 189, 0, 1),
(29, 'Organic Essential Oils Set', 'Set of 12 pure essential oils for aromatherapy. Includes lavender, eucalyptus, and more.', 39.00, 59.00, 120, 'BEAU-EOS001', 'https://images.unsplash.com/photo-1608571423902-eed4a5ad8108?w=400', 5, 4.6, 312, 1, 1),
(30, 'Electric Toothbrush Pro', 'Sonic electric toothbrush with 5 cleaning modes and smart timer. Includes 4 brush heads.', 79.00, 99.00, 90, 'BEAU-ETP001', 'https://images.unsplash.com/photo-1559467278-020d0b8e7fb9?w=400', 5, 4.8, 445, 0, 1),
(31, 'Vitamin Supplement Bundle', 'Complete daily vitamin pack with multivitamin, omega-3, and vitamin D. 30-day supply.', 49.00, 69.00, 200, 'BEAU-VSB001', 'https://images.unsplash.com/photo-1584308666744-24d5c474f2ae?w=400', 5, 4.5, 178, 0, 1),
(32, 'Makeup Brush Set Professional', '24-piece professional makeup brush set with vegan bristles and leather case.', 69.00, 99.00, 70, 'BEAU-MBS001', 'https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=400', 5, 4.7, 267, 1, 1),

-- Books & Media Products
(33, 'Bestseller Book Collection', 'Collection of 5 New York Times bestselling novels. Perfect for book lovers.', 59.00, 89.00, 100, 'BOOK-BBC001', 'https://images.unsplash.com/photo-1512820790803-83ca734da794?w=400', 6, 4.6, 145, 1, 1),
(34, 'Vinyl Record Player', 'Vintage-style turntable with built-in speakers and Bluetooth connectivity.', 149.00, 199.00, 40, 'BOOK-VRP001', 'https://images.unsplash.com/photo-1539375665275-f9de415ef9ac?w=400', 6, 4.7, 189, 1, 1),
(35, 'E-Reader Premium', 'Waterproof e-reader with 7" glare-free display and weeks of battery life. Holds thousands of books.', 179.00, 229.00, 55, 'BOOK-ERP001', 'https://images.unsplash.com/photo-1544716278-ca5e3f4abd8c?w=400', 6, 4.8, 312, 0, 1),
(36, 'Audiobook Subscription Card', '12-month audiobook subscription with unlimited listening. Access to 500,000+ titles.', 99.00, 149.00, 500, 'BOOK-ASC001', 'https://images.unsplash.com/photo-1478737270239-2f02b77fc618?w=400', 6, 4.5, 234, 0, 1);

SET IDENTITY_INSERT Products OFF;
GO

PRINT 'Products seeded successfully!';

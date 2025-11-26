-- Seed Reviews Data
USE ShopEaseDB;
GO

INSERT INTO Reviews (ProductId, UserId, Rating, Title, Comment, IsVerifiedPurchase, IsApproved)
VALUES
-- iPhone 15 Pro Max Reviews
(1, 2, 5, 'Best iPhone Ever!', 'The camera system is incredible and the titanium design feels premium. Battery life is amazing.', 1, 1),
(1, 3, 5, 'Worth Every Penny', 'Upgraded from iPhone 13 and the difference is night and day. Love the Action button!', 1, 1),
(1, 4, 4, 'Great but Expensive', 'Excellent phone but the price is steep. Performance is unmatched though.', 1, 1),

-- Samsung Galaxy S24 Ultra Reviews
(2, 5, 5, 'Android at its Best', 'The S Pen integration is seamless and Galaxy AI features are genuinely useful.', 1, 1),
(2, 7, 4, 'Amazing Camera', '200MP camera takes stunning photos. Battery could be better though.', 1, 1),

-- MacBook Pro Reviews
(3, 2, 5, 'Professional Powerhouse', 'Handles everything I throw at it. Video editing is buttery smooth.', 1, 1),
(3, 8, 5, 'Best Laptop I Have Owned', 'The M3 Max chip is insanely fast. Display is gorgeous.', 1, 1),

-- Sony Headphones Reviews
(4, 3, 5, 'Noise Cancellation King', 'Best ANC I have ever experienced. Sound quality is phenomenal.', 1, 1),
(4, 4, 5, 'Perfect for Travel', 'These headphones make long flights bearable. Highly recommend!', 1, 1),
(4, 9, 4, 'Great Sound', 'Excellent audio quality. Wish the ear cups were slightly larger.', 1, 1),

-- Leather Jacket Reviews
(9, 5, 5, 'Timeless Style', 'Quality leather and perfect fit. Gets better with age.', 1, 1),
(9, 7, 4, 'Great Jacket', 'Looks amazing but runs slightly small. Order a size up.', 1, 1),

-- Running Sneakers Reviews
(12, 2, 5, 'Best Running Shoes', 'Super comfortable and lightweight. Perfect for marathon training.', 1, 1),
(12, 8, 5, 'Game Changer', 'My feet thank me every run. Excellent cushioning.', 1, 1),
(12, 10, 4, 'Very Comfortable', 'Great shoes but wish they had more color options.', 1, 1),

-- Sectional Sofa Reviews
(15, 3, 5, 'Living Room Transformed', 'This sofa is incredibly comfortable and looks stunning.', 1, 1),
(15, 9, 4, 'Great Value', 'Excellent quality for the price. Assembly was straightforward.', 1, 1),

-- Memory Foam Mattress Reviews
(16, 4, 5, 'Best Sleep Ever', 'No more back pain! This mattress is a game changer.', 1, 1),
(16, 5, 5, 'Worth the Investment', 'Cooling technology actually works. Sleep so much better now.', 1, 1),

-- Yoga Mat Reviews
(21, 7, 5, 'Perfect for Practice', 'Great grip and cushioning. Alignment lines are helpful.', 1, 1),
(21, 9, 4, 'Good Quality', 'Nice mat but takes a while to lose the initial smell.', 1, 1),

-- Skincare Set Reviews
(27, 3, 5, 'Skin Transformation', 'My skin has never looked better. Worth every penny!', 1, 1),
(27, 5, 5, 'Amazing Results', 'Noticed improvement within 2 weeks. Love this set!', 1, 1),

-- Vinyl Record Player Reviews
(34, 2, 5, 'Nostalgic and Modern', 'Perfect blend of vintage aesthetics and modern features.', 1, 1),
(34, 10, 4, 'Great Sound', 'Sounds amazing. Bluetooth feature is a nice bonus.', 1, 1);

-- Update product ratings based on reviews
UPDATE p
SET 
    p.Rating = ROUND(r.AvgRating, 2),
    p.ReviewCount = r.ReviewCount
FROM Products p
INNER JOIN (
    SELECT ProductId, AVG(CAST(Rating AS DECIMAL(3,2))) AS AvgRating, COUNT(*) AS ReviewCount
    FROM Reviews
    WHERE IsApproved = 1
    GROUP BY ProductId
) r ON p.Id = r.ProductId;

PRINT 'Reviews seeded and product ratings updated successfully!';

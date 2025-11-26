-- Seed Categories Data
USE ShopEaseDB;
GO

-- Insert Categories
SET IDENTITY_INSERT Categories ON;

INSERT INTO Categories (Id, Name, Description, ImageUrl, ParentId, SortOrder, IsActive)
VALUES
(1, 'Electronics', 'Discover the latest gadgets, smartphones, laptops, and electronic accessories', 'https://images.unsplash.com/photo-1498049794561-7780e7231661?w=400', NULL, 1, 1),
(2, 'Fashion', 'Trendy clothing, shoes, and accessories for men and women', 'https://images.unsplash.com/photo-1445205170230-053b83016050?w=400', NULL, 2, 1),
(3, 'Home & Living', 'Furniture, decor, and essentials for your home', 'https://images.unsplash.com/photo-1484101403633-562f891dc89a?w=400', NULL, 3, 1),
(4, 'Sports & Outdoors', 'Equipment and gear for sports and outdoor activities', 'https://images.unsplash.com/photo-1461896836934- voices-of-the-world?w=400', NULL, 4, 1),
(5, 'Beauty & Health', 'Skincare, makeup, and wellness products', 'https://images.unsplash.com/photo-1596462502278-27bfdc403348?w=400', NULL, 5, 1),
(6, 'Books & Media', 'Books, music, movies, and digital content', 'https://images.unsplash.com/photo-1495446815901-a7297e633e8d?w=400', NULL, 6, 1);

SET IDENTITY_INSERT Categories OFF;
GO

PRINT 'Categories seeded successfully!';

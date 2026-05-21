-- SQL Script to Update Product Descriptions
-- Run this script if you prefer to manually update descriptions without running migrations

-- Update descriptions for seed products (IDs 1, 2, 3)
UPDATE Products 
SET Description = 'High-performance laptop with Intel i7 processor, 16GB RAM, 512GB SSD'
WHERE ProductId = 1 AND (Description IS NULL OR Description = '');

UPDATE Products 
SET Description = 'Latest Apple smartphone with A16 chip, 256GB storage'
WHERE ProductId = 2 AND (Description IS NULL OR Description = '');

UPDATE Products 
SET Description = 'Premium noise-cancelling wireless headphones'
WHERE ProductId = 3 AND (Description IS NULL OR Description = '');

-- Update all other products without descriptions
UPDATE Products 
SET Description = 'Product description coming soon'
WHERE (Description IS NULL OR Description = '') AND ProductId > 3;

-- Verify the update
SELECT ProductId, Name, Description FROM Products;

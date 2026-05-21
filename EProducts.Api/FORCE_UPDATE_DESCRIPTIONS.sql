-- FORCE UPDATE ALL PRODUCT DESCRIPTIONS
-- This script will update ALL products regardless of current description value

-- First, let's see what we have
SELECT ProductId, Name, ISNULL(Description, 'NULL') as Description, Price FROM Products;

-- Update ALL products with proper descriptions (forced update)
UPDATE Products SET Description = 'High-performance laptop with Intel i7 processor, 16GB RAM, 512GB SSD' WHERE ProductId = 1;
UPDATE Products SET Description = 'Latest Apple smartphone with A16 chip, 256GB storage' WHERE ProductId = 2;
UPDATE Products SET Description = 'Premium noise-cancelling wireless headphones' WHERE ProductId = 3;

-- For any other products, set a default description
UPDATE Products 
SET Description = 'Discover this amazing product - perfect for your needs! Contact us for more details.'
WHERE ProductId > 3;

-- Verify the changes
SELECT ProductId, Name, Description, Price FROM Products;

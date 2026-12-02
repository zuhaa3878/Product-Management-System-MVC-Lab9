-- Product Store (SMT Lab 09) - database script
-- The same products table is also used by Lab 09 (MVC) and Lab 10 (API).
-- Run this script in SQL Server / LocalDB before running the application.

CREATE DATABASE ProductStoreDB;
GO

USE ProductStoreDB;
GO

CREATE TABLE dbo.products
(
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Title       NVARCHAR(50)  NOT NULL,
    Brand         NVARCHAR(40)  NULL,
    Description NVARCHAR(250) NOT NULL,
    ImagePath   NVARCHAR(255) NOT NULL DEFAULT '',
    Price       INT           NOT NULL DEFAULT 0,
    Quantity    INT           NOT NULL DEFAULT 0,
    Status      NVARCHAR(20)  NOT NULL DEFAULT 'Active'
);
GO

INSERT INTO dbo.products (Title, Brand, Description, ImagePath, Price, Quantity, Status)
VALUES
('Bluetooth Speaker', 'JBL', 'Portable Bluetooth speaker with deep bass sound.', '', 5500, 35, 'Active'),
('Laptop Stand', 'Generic', 'Adjustable aluminium stand for laptops.', '', 3800, 50, 'Active'),
('HD Webcam', 'Logitech', '1080p webcam with built-in microphone.', '', 6200, 28, 'Active'),
('Power Bank 20000mAh', 'Anker', 'Fast charging power bank with two USB ports.', '', 4500, 75, 'Active');
GO

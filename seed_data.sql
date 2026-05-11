-- ============================================================
-- FmartDB - Script Insert Dữ Liệu Test
-- Chạy script này SAU KHI đã apply EF Core migration
-- (dotnet ef database update)
-- ------------------------------------------------------------
-- TÀI KHOẢN TEST:
--   admin      / Admin@123       (Quản trị viên)
--   manager1   / Manage@123      (Quản lý)
--   staff1     / Staff@123       (Nhân viên 1)
--   staff2     / Staff@123       (Nhân viên 2)
--   customer1  / Customer@123    (Sinh viên SE)
--   customer2  / Customer@123    (Sinh viên AI)
--   customer3  / Customer@123    (Sinh viên IA)
-- ============================================================

USE FmartDB;
GO

SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Xóa dữ liệu cũ theo đúng thứ tự FK (để script có thể chạy lại nhiều lần)
    PRINT 'Dọn dữ liệu cũ (nếu có)...';

    DELETE FROM Wishlists         WHERE WishlistID         BETWEEN 1 AND 6;
    DELETE FROM ShoppingCarts     WHERE CartID             BETWEEN 1 AND 6;
    DELETE FROM Reviews           WHERE ReviewID           BETWEEN 1 AND 5;
    DELETE FROM CouponUsages      WHERE UsageID            BETWEEN 1 AND 99;
    DELETE FROM PromotionProducts WHERE PromotionProductID BETWEEN 1 AND 3;
    DELETE FROM Coupons           WHERE CouponID           BETWEEN 1 AND 2;
    DELETE FROM Promotions        WHERE PromotionID        BETWEEN 1 AND 2;
    DELETE FROM Payments          WHERE PaymentID          BETWEEN 1 AND 4;
    DELETE FROM OrderDetails      WHERE OrderDetailID      BETWEEN 1 AND 19;
    DELETE FROM Orders            WHERE OrderID            BETWEEN 1 AND 6;
    DELETE FROM StockMovements    WHERE MovementID         BETWEEN 1 AND 15;
    DELETE FROM ImportDetails     WHERE ImportDetailID     BETWEEN 1 AND 15;
    DELETE FROM ImportReceipts    WHERE ImportID           BETWEEN 1 AND 3;
    DELETE FROM Inventories       WHERE InventoryID        BETWEEN 1 AND 15;
    DELETE FROM ProductImages     WHERE ImageID            BETWEEN 1 AND 15;
    DELETE FROM Products          WHERE ProductID          BETWEEN 1 AND 15;
    DELETE FROM Users             WHERE UserID             BETWEEN 1 AND 7;
    DELETE FROM Suppliers         WHERE SupplierID         BETWEEN 1 AND 3;
    DELETE FROM Warehouses        WHERE WarehouseID        BETWEEN 1 AND 2;
    -- Xóa sub-categories trước, sau đó parent
    DELETE FROM Categories        WHERE CategoryID         BETWEEN 4 AND 8;
    DELETE FROM Categories        WHERE CategoryID         BETWEEN 1 AND 3;

    PRINT 'Đang seed dữ liệu...';

    -- ========================================================
    -- 1. CATEGORIES (Roles đã được seed bởi EF Migration)
    -- ========================================================
    SET IDENTITY_INSERT Categories ON;

    INSERT INTO Categories (CategoryID, CategoryName, Description, ParentCategoryID, ImageUrl, IsActive, CreatedDate, DisplayOrder) VALUES
    (1, N'Thực phẩm & Đồ uống',  N'Thực phẩm, đồ ăn và đồ uống các loại',          NULL, NULL, 1, GETUTCDATE(), 1),
    (2, N'Đồ dùng học tập',       N'Sách, vở, văn phòng phẩm và dụng cụ học tập',   NULL, NULL, 1, GETUTCDATE(), 2),
    (3, N'Chăm sóc cá nhân',      N'Các sản phẩm vệ sinh và chăm sóc cá nhân',       NULL, NULL, 1, GETUTCDATE(), 3),
    (4, N'Đồ ăn nhanh',           N'Mì gói, bánh mì và đồ ăn tiện lợi',              1,    NULL, 1, GETUTCDATE(), 4),
    (5, N'Nước giải khát',         N'Nước ngọt, nước suối, sữa và đồ uống',           1,    NULL, 1, GETUTCDATE(), 5),
    (6, N'Sách & Vở',             N'Sách giáo khoa, vở viết các loại',               2,    NULL, 1, GETUTCDATE(), 6),
    (7, N'Văn phòng phẩm',        N'Bút, thước và các dụng cụ học tập',              2,    NULL, 1, GETUTCDATE(), 7),
    (8, N'Vệ sinh cá nhân',       N'Xà phòng, dầu gội, kem đánh răng',               3,    NULL, 1, GETUTCDATE(), 8);

    SET IDENTITY_INSERT Categories OFF;

    -- ========================================================
    -- 2. SUPPLIERS
    -- ========================================================
    SET IDENTITY_INSERT Suppliers ON;

    INSERT INTO Suppliers (SupplierID, SupplierName, ContactPerson, PhoneNumber, Email, Address, TaxCode, IsActive, CreatedDate, Notes) VALUES
    (1, N'VinaMilk',       N'Nguyễn Văn Minh', N'028-38299321', N'purchase@vinamilk.com.vn', N'10 Tân Trào, Tân Phú, Q.7, TP.HCM',                          N'0300588569', 1, GETUTCDATE(), N'Nhà cung cấp sữa và đồ uống hàng đầu Việt Nam'),
    (2, N'Masan Consumer', N'Trần Thị Hoa',    N'028-62639888', N'info@masanconsumer.com',    N'Tầng 12, Kumho Asiana Plaza, 39 Lê Duẩn, Q.1, TP.HCM',      N'0302235525', 1, GETUTCDATE(), N'Nhà cung cấp thực phẩm & FMCG'),
    (3, N'Thiên Long',     N'Lê Văn Hải',      N'028-38611234', N'info@thienlong.com.vn',     N'126 Nguyễn Thị Thập, Q.7, TP.HCM',                          N'0302248556', 1, GETUTCDATE(), N'Nhà cung cấp văn phòng phẩm và dụng cụ học tập');

    SET IDENTITY_INSERT Suppliers OFF;

    -- ========================================================
    -- 3. WAREHOUSES
    -- ========================================================
    SET IDENTITY_INSERT Warehouses ON;

    INSERT INTO Warehouses (WarehouseID, WarehouseName, Location) VALUES
    (1, N'Kho Chính FPT HCM',  N'Tầng B1, Tòa nhà FPT, Khu công nghệ cao, Q.9, TP.HCM'),
    (2, N'Kho Dự Phòng',        N'Phòng 102, Ký túc xá FPT, Q.9, TP.HCM');

    SET IDENTITY_INSERT Warehouses OFF;

    -- ========================================================
    -- 4. USERS
    -- RoleID: 1=Admin, 2=Customer, 3=Staff, 4=Management
    -- Gender:  0=Male, 1=Female, 2=Other
    -- PasswordHash được tạo bằng BCrypt.Net-Next v4 (cost=11)
    -- ========================================================
    SET IDENTITY_INSERT Users ON;

    INSERT INTO Users (UserID, Username, Email, PasswordHash, FullName, PhoneNumber, Address, DateOfBirth, Gender, RoleID, IsActive, CreatedDate, StudentID, Department) VALUES
    (1, 'admin',     'admin@fmart.vn',          '$2a$11$W5ga8Wp0jTn7mZ82WuenI.2POv5cKqo1G5MeQxAmgUeEzKwJ7f2NG', N'Quản Trị Viên',        '0901000001', N'FPT University, TP.HCM', NULL,               NULL, 1, 1, GETUTCDATE(), NULL,       NULL),
    (2, 'manager1',  'manager@fmart.vn',         '$2a$11$FSudpPGFPbz27LBOWbt0suOLx5Il9TDhxPDyBHTQXo5sFAVsLwZp.', N'Nguyễn Thị Quản Lý',   '0901000002', N'FPT University, TP.HCM', '1985-05-15',       1,    4, 1, GETUTCDATE(), NULL,       N'Ban Giám Đốc'),
    (3, 'staff1',    'staff1@fmart.vn',           '$2a$11$Sn.lJdlo9kDJAsHC4W1zfOL6RoEVJens3OZCp0qySuUwRGMcanQ7m', N'Trần Văn Nhân Viên',   '0901000003', N'FPT University, TP.HCM', '1998-03-20',       0,    3, 1, GETUTCDATE(), NULL,       N'Thu Ngân'),
    (4, 'staff2',    'staff2@fmart.vn',           '$2a$11$Sn.lJdlo9kDJAsHC4W1zfOL6RoEVJens3OZCp0qySuUwRGMcanQ7m', N'Lê Thị Nhân Viên',     '0901000004', N'FPT University, TP.HCM', '1999-07-10',       1,    3, 1, GETUTCDATE(), NULL,       N'Bán Hàng'),
    (5, 'customer1', 'customer1@fpt.edu.vn',     '$2a$11$QsV18.YohjTwSxZRWrODoOxiYX4YQ3ml3nOUgX/Dockk5y8YTCm.W', N'Nguyễn Minh Khoa',     '0912345001', N'KTX FPT P.315, Q.9, TP.HCM', '2003-01-15',  0,    2, 1, GETUTCDATE(), 'SE123456', N'Software Engineering'),
    (6, 'customer2', 'customer2@fpt.edu.vn',     '$2a$11$QsV18.YohjTwSxZRWrODoOxiYX4YQ3ml3nOUgX/Dockk5y8YTCm.W', N'Trần Thị Lan Anh',     '0912345002', N'KTX FPT P.201, Q.9, TP.HCM', '2003-05-20',  1,    2, 1, GETUTCDATE(), 'AI654321', N'Artificial Intelligence'),
    (7, 'customer3', 'customer3@fpt.edu.vn',     '$2a$11$QsV18.YohjTwSxZRWrODoOxiYX4YQ3ml3nOUgX/Dockk5y8YTCm.W', N'Phạm Đức Toàn',        '0912345003', N'KTX FPT P.102, Q.9, TP.HCM', '2004-09-08',  0,    2, 1, GETUTCDATE(), 'IA456789', N'Information Assurance');

    SET IDENTITY_INSERT Users OFF;

    -- ========================================================
    -- 5. PRODUCTS
    -- ========================================================
    SET IDENTITY_INSERT Products ON;

    INSERT INTO Products (ProductID, ProductName, SKU, Barcode, CategoryID, SupplierID, Description, Unit, CostPrice, SellingPrice, MinStockLevel, IsActive, CreatedDate, Weight, Brand, Origin) VALUES
    (1,  N'Sữa tươi VinaMilk 180ml',      'SKU-001', '8934563142008', 5, 1, N'Sữa tươi tiệt trùng VinaMilk hộp giấy 180ml',          N'Hộp',   7500,  10000, 50,  1, GETUTCDATE(), 0.18,  N'VinaMilk',    N'Việt Nam'),
    (2,  N'Sữa tươi VinaMilk 1L',          'SKU-002', '8934563139610', 5, 1, N'Sữa tươi tiệt trùng VinaMilk hộp giấy 1 lít',          N'Hộp',  25000,  32000, 30,  1, GETUTCDATE(), 1.00,  N'VinaMilk',    N'Việt Nam'),
    (3,  N'Mì gói Kokomi tôm chua cay',    'SKU-003', '8934804000018', 4, 2, N'Mì tôm chua cay Kokomi đặc biệt gói 75g',              N'Gói',   4000,   6000, 100, 1, GETUTCDATE(), 0.075, N'Kokomi',      N'Việt Nam'),
    (4,  N'Mì gói Hảo Hảo tôm chua cay',  'SKU-004', '8934804020023', 4, 2, N'Mì tôm chua cay Hảo Hảo gói 75g',                     N'Gói',   3500,   5500, 100, 1, GETUTCDATE(), 0.075, N'Hảo Hảo',    N'Việt Nam'),
    (5,  N'Nước suối Aquafina 500ml',       'SKU-005', '8936004310216', 5, 2, N'Nước tinh khiết Aquafina đóng chai 500ml',             N'Chai',  3000,   5000, 80,  1, GETUTCDATE(), 0.5,   N'Aquafina',    N'Việt Nam'),
    (6,  N'Coca Cola lon 330ml',            'SKU-006', '5449000000439', 5, 2, N'Nước ngọt có ga Coca Cola lon nhôm 330ml',             N'Lon',   7000,  10000, 50,  1, GETUTCDATE(), 0.33,  N'Coca-Cola',   N'Việt Nam'),
    (7,  N'Pepsi lon 330ml',                'SKU-007', '5449000133328', 5, 2, N'Nước ngọt có ga Pepsi lon nhôm 330ml',                 N'Lon',   6500,   9000, 50,  1, GETUTCDATE(), 0.33,  N'Pepsi',       N'Việt Nam'),
    (8,  N'Vở kẻ ngang 200 trang',         'SKU-008', '8934604007002', 6, 3, N'Vở kẻ ngang 200 trang Thiên Long giấy trắng 70gsm',   N'Quyển', 8000,  12000, 200, 1, GETUTCDATE(), 0.3,   N'Thiên Long',  N'Việt Nam'),
    (9,  N'Vở kẻ ngang 100 trang',         'SKU-009', '8934604006005', 6, 3, N'Vở kẻ ngang 100 trang Thiên Long giấy trắng 70gsm',   N'Quyển', 4500,   7000, 200, 1, GETUTCDATE(), 0.15,  N'Thiên Long',  N'Việt Nam'),
    (10, N'Bút bi Thiên Long 0.5mm',        'SKU-010', '8934604010002', 7, 3, N'Bút bi Thiên Long TL-027 mực xanh 0.5mm',             N'Cây',   2000,   3500, 300, 1, GETUTCDATE(), 0.01,  N'Thiên Long',  N'Việt Nam'),
    (11, N'Bút chì 2B Hồng Hà',            'SKU-011', '8934604045004', 7, 3, N'Bút chì 2B Hồng Hà ruột chì đậm, đầu tẩy',           N'Cây',   1500,   2500, 300, 1, GETUTCDATE(), 0.01,  N'Hồng Hà',    N'Việt Nam'),
    (12, N'Dầu gội Clear Men 170ml',        'SKU-012', '8935024169043', 8, 2, N'Dầu gội Clear Men mát lạnh sạch gàu 170ml',           N'Chai', 28000,  39000, 40,  1, GETUTCDATE(), 0.17,  N'Clear',       N'Việt Nam'),
    (13, N'Kem đánh răng Colgate 200g',     'SKU-013', '8934868015062', 8, 2, N'Kem đánh răng Colgate Triple Action 200g',            N'Tuýp', 25000,  35000, 40,  1, GETUTCDATE(), 0.2,   N'Colgate',     N'Việt Nam'),
    (14, N'Xà phòng Dove 100g',             'SKU-014', '8710908990601', 8, 2, N'Bánh xà phòng Dove dưỡng ẩm 100g',                   N'Bánh', 15000,  22000, 50,  1, GETUTCDATE(), 0.1,   N'Dove',        N'Việt Nam'),
    (15, N'Khăn giấy Kleenex hộp 100 tờ', 'SKU-015', '5029053017358', 8, 2, N'Khăn giấy lau mặt Kleenex mềm mại hộp 100 tờ',       N'Hộp',  18000,  27000, 50,  1, GETUTCDATE(), 0.15,  N'Kleenex',     N'Việt Nam');

    SET IDENTITY_INSERT Products OFF;

    -- ========================================================
    -- 6. PRODUCT IMAGES
    -- ========================================================
    SET IDENTITY_INSERT ProductImages ON;

    INSERT INTO ProductImages (ImageID, ProductID, ImageUrl, AltText, IsMainImage, DisplayOrder, CreatedDate) VALUES
    (1,  1,  'https://placehold.co/400x400?text=SuaTuoi180ml', N'Sữa tươi VinaMilk 180ml',    1, 1, GETUTCDATE()),
    (2,  2,  'https://placehold.co/400x400?text=SuaTuoi1L',    N'Sữa tươi VinaMilk 1L',       1, 1, GETUTCDATE()),
    (3,  3,  'https://placehold.co/400x400?text=MiKokomi',     N'Mì gói Kokomi',               1, 1, GETUTCDATE()),
    (4,  4,  'https://placehold.co/400x400?text=MiHaoHao',     N'Mì gói Hảo Hảo',             1, 1, GETUTCDATE()),
    (5,  5,  'https://placehold.co/400x400?text=Aquafina',     N'Nước suối Aquafina 500ml',    1, 1, GETUTCDATE()),
    (6,  6,  'https://placehold.co/400x400?text=CocaCola',     N'Coca Cola lon 330ml',         1, 1, GETUTCDATE()),
    (7,  7,  'https://placehold.co/400x400?text=Pepsi',        N'Pepsi lon 330ml',             1, 1, GETUTCDATE()),
    (8,  8,  'https://placehold.co/400x400?text=Vo200T',       N'Vở kẻ ngang 200 trang',      1, 1, GETUTCDATE()),
    (9,  9,  'https://placehold.co/400x400?text=Vo100T',       N'Vở kẻ ngang 100 trang',      1, 1, GETUTCDATE()),
    (10, 10, 'https://placehold.co/400x400?text=ButBi',        N'Bút bi Thiên Long 0.5mm',    1, 1, GETUTCDATE()),
    (11, 11, 'https://placehold.co/400x400?text=ButChi2B',     N'Bút chì 2B Hồng Hà',        1, 1, GETUTCDATE()),
    (12, 12, 'https://placehold.co/400x400?text=DauGoiClear',  N'Dầu gội Clear Men 170ml',    1, 1, GETUTCDATE()),
    (13, 13, 'https://placehold.co/400x400?text=KemDanhRang',  N'Kem đánh răng Colgate 200g', 1, 1, GETUTCDATE()),
    (14, 14, 'https://placehold.co/400x400?text=XaPhoong',     N'Xà phòng Dove 100g',         1, 1, GETUTCDATE()),
    (15, 15, 'https://placehold.co/400x400?text=KhanGiay',     N'Khăn giấy Kleenex',          1, 1, GETUTCDATE());

    SET IDENTITY_INSERT ProductImages OFF;

    -- ========================================================
    -- 7. INVENTORIES
    -- ========================================================
    SET IDENTITY_INSERT Inventories ON;

    INSERT INTO Inventories (InventoryID, ProductID, CurrentStock, ReservedStock, LastStockUpdate, Location) VALUES
    (1,   1, 200, 5,  GETUTCDATE(), N'Kệ A1'),
    (2,   2, 100, 2,  GETUTCDATE(), N'Kệ A1'),
    (3,   3, 500, 10, GETUTCDATE(), N'Kệ A2'),
    (4,   4, 500, 8,  GETUTCDATE(), N'Kệ A2'),
    (5,   5, 300, 0,  GETUTCDATE(), N'Kệ A3'),
    (6,   6, 150, 5,  GETUTCDATE(), N'Kệ A3'),
    (7,   7, 150, 3,  GETUTCDATE(), N'Kệ A3'),
    (8,   8, 400, 20, GETUTCDATE(), N'Kệ B1'),
    (9,   9, 600, 15, GETUTCDATE(), N'Kệ B1'),
    (10, 10, 800, 30, GETUTCDATE(), N'Kệ B2'),
    (11, 11, 700, 25, GETUTCDATE(), N'Kệ B2'),
    (12, 12,  80,  2, GETUTCDATE(), N'Kệ C1'),
    (13, 13,  90,  3, GETUTCDATE(), N'Kệ C1'),
    (14, 14, 120,  4, GETUTCDATE(), N'Kệ C1'),
    (15, 15, 100,  0, GETUTCDATE(), N'Kệ C2');

    SET IDENTITY_INSERT Inventories OFF;

    -- ========================================================
    -- 8. IMPORT RECEIPTS
    -- ========================================================
    SET IDENTITY_INSERT ImportReceipts ON;

    INSERT INTO ImportReceipts (ImportID, SupplierID, WarehouseID, ImportDate, Notes) VALUES
    (1, 1, 1, DATEADD(day, -30, GETUTCDATE()), N'Nhập hàng tháng 2 - VinaMilk'),
    (2, 2, 1, DATEADD(day, -25, GETUTCDATE()), N'Nhập hàng tháng 2 - Masan Consumer'),
    (3, 3, 1, DATEADD(day, -20, GETUTCDATE()), N'Nhập hàng tháng 2 - Thiên Long');

    SET IDENTITY_INSERT ImportReceipts OFF;

    -- ========================================================
    -- 9. IMPORT DETAILS
    -- ========================================================
    SET IDENTITY_INSERT ImportDetails ON;

    INSERT INTO ImportDetails (ImportDetailID, ImportID, ProductID, Quantity, UnitPrice) VALUES
    (1,  1,  1,  500, 7500),
    (2,  1,  2,  200, 25000),
    (3,  2,  3,  1000, 4000),
    (4,  2,  4,  1000, 3500),
    (5,  2,  5,  500,  3000),
    (6,  2,  6,  300,  7000),
    (7,  2,  7,  300,  6500),
    (8,  2,  12, 100,  28000),
    (9,  2,  13, 100,  25000),
    (10, 2,  14, 150,  15000),
    (11, 2,  15, 150,  18000),
    (12, 3,  8,  600,  8000),
    (13, 3,  9,  800,  4500),
    (14, 3,  10, 1000, 2000),
    (15, 3,  11, 1000, 1500);

    SET IDENTITY_INSERT ImportDetails OFF;

    -- ========================================================
    -- 10. STOCK MOVEMENTS (nhập kho ban đầu)
    -- MovementType: Import=0, Export=1, Adjustment=2, Return=3
    -- ========================================================
    SET IDENTITY_INSERT StockMovements ON;

    INSERT INTO StockMovements (MovementID, ProductID, MovementType, Quantity, Reason, ReferenceID, ReferenceType, MovementDate, CreatedBy, Notes, UnitCost) VALUES
    (1,  1,  0, 500,  N'Nhập hàng từ VinaMilk',   1, 'ImportReceipt', DATEADD(day,-30,GETUTCDATE()), 3, NULL, 7500),
    (2,  2,  0, 200,  N'Nhập hàng từ VinaMilk',   1, 'ImportReceipt', DATEADD(day,-30,GETUTCDATE()), 3, NULL, 25000),
    (3,  3,  0, 1000, N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 4000),
    (4,  4,  0, 1000, N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 3500),
    (5,  5,  0, 500,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 3000),
    (6,  6,  0, 300,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 7000),
    (7,  7,  0, 300,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 6500),
    (8,  8,  0, 600,  N'Nhập hàng từ Thiên Long',  3, 'ImportReceipt', DATEADD(day,-20,GETUTCDATE()), 3, NULL, 8000),
    (9,  9,  0, 800,  N'Nhập hàng từ Thiên Long',  3, 'ImportReceipt', DATEADD(day,-20,GETUTCDATE()), 3, NULL, 4500),
    (10, 10, 0, 1000, N'Nhập hàng từ Thiên Long',  3, 'ImportReceipt', DATEADD(day,-20,GETUTCDATE()), 3, NULL, 2000),
    (11, 11, 0, 1000, N'Nhập hàng từ Thiên Long',  3, 'ImportReceipt', DATEADD(day,-20,GETUTCDATE()), 3, NULL, 1500),
    (12, 12, 0, 100,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 28000),
    (13, 13, 0, 100,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 25000),
    (14, 14, 0, 150,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 15000),
    (15, 15, 0, 150,  N'Nhập hàng từ Masan',       2, 'ImportReceipt', DATEADD(day,-25,GETUTCDATE()), 3, NULL, 18000);

    SET IDENTITY_INSERT StockMovements OFF;

    -- ========================================================
    -- 11. ORDERS
    -- OrderStatus: Pending=0, Confirmed=1, Processing=2
    --              Shipped=3, Delivered=4, Completed=5
    --              Cancelled=6, Refunded=7
    -- OrderType:   Online=0, InStore=1
    -- PaymentStatus: Pending=0, Paid=1, Failed=2, Refunded=3
    -- PaymentMethod: Cash=0, QRCode=1, BankTransfer=2, CreditCard=3
    -- ========================================================
    SET IDENTITY_INSERT Orders ON;

    INSERT INTO Orders (OrderID, OrderNumber, CustomerID, OrderDate, OrderType, Status, TotalAmount, DiscountAmount, TaxAmount, FinalAmount, PaymentStatus, PaymentMethod, DeliveryAddress, DeliveryDate, CompletedDate, ProcessedBy, Notes) VALUES
    -- Đã hoàn thành
    (1, 'ORD-20260201', 5, DATEADD(day,-20,GETUTCDATE()), 1, 5, 62500,   0, 0,  62500,  1, 0, NULL,                                NULL,                           DATEADD(day,-20,GETUTCDATE()), 3, N'Thanh toán tiền mặt tại quầy'),
    (2, 'ORD-20260205', 6, DATEADD(day,-15,GETUTCDATE()), 0, 5, 91500,   0, 0,  91500,  1, 1, N'KTX FPT P.201, Q.9, TP.HCM',      DATEADD(day,-14,GETUTCDATE()),   DATEADD(day,-14,GETUTCDATE()), 4, N'Giao lên KTX thành công'),
    (3, 'ORD-20260210', 7, DATEADD(day,-10,GETUTCDATE()), 1, 5, 44500,   0, 0,  44500,  1, 1, NULL,                                NULL,                           DATEADD(day,-10,GETUTCDATE()), 3, N'Thanh toán QR tại quầy'),
    (4, 'ORD-20260215', 5, DATEADD(day,-5, GETUTCDATE()), 0, 4, 113000,  0, 0, 113000,  1, 2, N'KTX FPT P.315, Q.9, TP.HCM',      DATEADD(day,-4, GETUTCDATE()),   NULL,                          4, NULL),
    -- Đang xử lý
    (5, 'ORD-20260301', 6, DATEADD(day,-2, GETUTCDATE()), 1, 1, 37000,   0, 0,  37000,  0, 0, NULL,                                NULL,                           NULL,                          3, N'Đã xác nhận, đang chuẩn bị hàng'),
    -- Chờ xác nhận
    (6, 'ORD-20260305', 7, DATEADD(day,-1, GETUTCDATE()), 0, 0, 54500,   0, 0,  54500,  0, 1, N'KTX FPT P.102, Q.9, TP.HCM',      NULL,                           NULL,                          NULL, N'Chờ nhân viên xác nhận');

    SET IDENTITY_INSERT Orders OFF;

    -- ========================================================
    -- 12. ORDER DETAILS
    -- ========================================================
    SET IDENTITY_INSERT OrderDetails ON;

    INSERT INTO OrderDetails (OrderDetailID, OrderID, ProductID, Quantity, UnitPrice, DiscountPercent, DiscountAmount, TotalPrice) VALUES
    -- Order 1: customer1 mua tại quầy (tổng 62500)
    (1,  1,  3,  5, 6000,  0, 0, 30000),   -- 5 × Mì Kokomi
    (2,  1,  5,  3, 5000,  0, 0, 15000),   -- 3 × Aquafina
    (3,  1,  1,  1, 10000, 0, 0, 10000),   -- 1 × Sữa 180ml
    (4,  1,  11, 3, 2500,  0, 0,  7500),   -- 3 × Bút chì 2B

    -- Order 2: customer2 đặt online (tổng 91500)
    (5,  2,  8,  3, 12000, 0, 0, 36000),   -- 3 × Vở 200 trang
    (6,  2,  10, 5, 3500,  0, 0, 17500),   -- 5 × Bút bi
    (7,  2,  6,  2, 10000, 0, 0, 20000),   -- 2 × Coca Cola
    (8,  2,  7,  2, 9000,  0, 0, 18000),   -- 2 × Pepsi

    -- Order 3: customer3 mua tại quầy (tổng 44500)
    (9,  3,  4,  4, 5500,  0, 0, 22000),   -- 4 × Mì Hảo Hảo
    (10, 3,  5,  3, 5000,  0, 0, 15000),   -- 3 × Aquafina
    (11, 3,  11, 3, 2500,  0, 0,  7500),   -- 3 × Bút chì 2B

    -- Order 4: customer1 đặt online (tổng 113000)
    (12, 4,  12, 2, 39000, 0, 0, 78000),   -- 2 × Dầu gội Clear
    (13, 4,  13, 1, 35000, 0, 0, 35000),   -- 1 × Kem đánh răng Colgate

    -- Order 5: customer2 mua tại quầy (tổng 37000)
    (14, 5,  1,  2, 10000, 0, 0, 20000),   -- 2 × Sữa 180ml
    (15, 5,  5,  2, 5000,  0, 0, 10000),   -- 2 × Aquafina
    (16, 5,  10, 2, 3500,  0, 0,  7000),   -- 2 × Bút bi

    -- Order 6: customer3 đặt online (tổng 54500)
    (17, 6,  3,  5, 6000,  0, 0, 30000),   -- 5 × Mì Kokomi
    (18, 6,  9,  2, 7000,  0, 0, 14000),   -- 2 × Vở 100 trang
    (19, 6,  10, 3, 3500,  0, 0, 10500);   -- 3 × Bút bi

    SET IDENTITY_INSERT OrderDetails OFF;

    -- ========================================================
    -- 13. PAYMENTS (cho các đơn đã thanh toán)
    -- ========================================================
    SET IDENTITY_INSERT Payments ON;

    INSERT INTO Payments (PaymentID, OrderID, PaymentMethod, PaymentProvider, Amount, TransactionID, Status, PaymentDate, ProcessedBy, Notes) VALUES
    (1, 1, 0, N'Tiền mặt',     62500,  NULL,               1, DATEADD(day,-20,GETUTCDATE()), 3, N'Thanh toán tiền mặt'),
    (2, 2, 1, N'VNPay QRCode', 91500,  'VNPAY-TXN-000002', 1, DATEADD(day,-14,GETUTCDATE()), 4, N'Thanh toán QR VNPay thành công'),
    (3, 3, 1, N'VNPay QRCode', 44500,  'VNPAY-TXN-000003', 1, DATEADD(day,-10,GETUTCDATE()), 3, N'Thanh toán QR VNPay thành công'),
    (4, 4, 2, N'MBBank',       113000, 'MBBANK-TXN-000004',1, DATEADD(day,-5, GETUTCDATE()), 4, N'Chuyển khoản MBBank thành công');

    SET IDENTITY_INSERT Payments OFF;

    -- ========================================================
    -- 14. PROMOTIONS
    -- PromotionType: Percentage=0, FixedAmount=1, BuyXGetY=2
    -- ========================================================
    SET IDENTITY_INSERT Promotions ON;

    INSERT INTO Promotions (PromotionID, PromotionName, Description, PromotionType, DiscountValue, MinOrderAmount, MaxDiscountAmount, StartDate, EndDate, UsageLimit, UsageCount, IsActive, CreatedBy, CreatedDate) VALUES
    (1, N'Giảm 10% Đồ Ăn Nhanh Tháng 3',   N'Giảm 10% tất cả sản phẩm danh mục Đồ ăn nhanh trong tháng 3',    0, 10.00, 30000.00, 15000.00, '2026-03-01', '2026-03-31', 500, 0, 1, 2, GETUTCDATE()),
    (2, N'Flash Sale Đồ Dùng Học Tập',       N'Giảm 2000đ mỗi sản phẩm đồ dùng học tập từ 1-15/3',             1,  2000, 20000.00, NULL,      '2026-03-01', '2026-03-15', 200, 0, 1, 2, GETUTCDATE());

    SET IDENTITY_INSERT Promotions OFF;

    -- ========================================================
    -- 15. PROMOTION PRODUCTS (liên kết khuyến mãi - danh mục)
    -- ========================================================
    SET IDENTITY_INSERT PromotionProducts ON;

    INSERT INTO PromotionProducts (PromotionProductID, PromotionID, ProductID, CategoryID) VALUES
    (1, 1, NULL, 4),   -- Promotion 1 áp dụng cho toàn bộ CategoryID=4 (Đồ ăn nhanh)
    (2, 2, NULL, 6),   -- Promotion 2 áp dụng cho toàn bộ CategoryID=6 (Sách & Vở)
    (3, 2, NULL, 7);   -- Promotion 2 áp dụng cho toàn bộ CategoryID=7 (Văn phòng phẩm)

    SET IDENTITY_INSERT PromotionProducts OFF;

    -- ========================================================
    -- 16. COUPONS
    -- DiscountType: Percentage=0, FixedAmount=1
    -- ========================================================
    SET IDENTITY_INSERT Coupons ON;

    INSERT INTO Coupons (CouponID, CouponCode, CouponName, Description, DiscountType, DiscountValue, MinOrderAmount, MaxDiscountAmount, UsageLimit, UsageCount, UserLimit, StartDate, EndDate, IsActive, CreatedBy, CreatedDate) VALUES
    (1, 'FMART10',   N'Giảm 10% Đơn Từ 50K', N'Giảm 10% cho đơn hàng từ 50,000đ, tối đa 20,000đ',        0, 10.00,  50000.00, 20000.00, 100, 0, 1, '2026-03-01', '2026-06-30', 1, 2, GETUTCDATE()),
    (2, 'WELCOME15', N'Tặng 15K Khách Mới',   N'Giảm trực tiếp 15,000đ cho đơn từ 30,000đ - dành 1 lần',  1, 15000, 30000.00, NULL,      500, 0, 1, '2026-01-01', '2026-12-31', 1, 2, GETUTCDATE());

    SET IDENTITY_INSERT Coupons OFF;

    -- ========================================================
    -- 17. REVIEWS (từ các đơn đã hoàn thành)
    -- ========================================================
    SET IDENTITY_INSERT Reviews ON;

    INSERT INTO Reviews (ReviewID, ProductID, UserID, OrderID, Rating, ReviewTitle, ReviewContent, IsVerifiedPurchase, IsApproved, CreatedDate, ApprovedBy, ApprovedDate) VALUES
    (1, 3,  5, 1, 5, N'Ngon, rẻ, tiện',          N'Mì ngon, giá hợp lý, phù hợp ăn đêm khi học bài. Sẽ mua lại!',   1, 1, DATEADD(day,-19,GETUTCDATE()), 1, DATEADD(day,-18,GETUTCDATE())),
    (2, 5,  5, 1, 4, N'Nước mát, giải nhiệt tốt', N'Nước sạch, mát lạnh. Giá có hơi cao so với căn tin nhưng tiện.',  1, 1, DATEADD(day,-19,GETUTCDATE()), 1, DATEADD(day,-18,GETUTCDATE())),
    (3, 8,  6, 2, 5, N'Vở đẹp, giấy tốt',         N'Giấy trắng, dày, không lem mực. Rất hài lòng!',                  1, 1, DATEADD(day,-14,GETUTCDATE()), 2, DATEADD(day,-13,GETUTCDATE())),
    (4, 6,  6, 2, 4, N'Coca Cola ngon như mọi khi', N'Mua về uống mát, đủ que. Giao hàng nhanh.',                     1, 1, DATEADD(day,-14,GETUTCDATE()), 2, DATEADD(day,-13,GETUTCDATE())),
    (5, 4,  7, 3, 3, N'Tạm được',                  N'Mì hơi mặn nhưng ăn được. Túi hơi mỏng dễ rách.',               1, 1, DATEADD(day,-9, GETUTCDATE()), 1, DATEADD(day,-8, GETUTCDATE()));

    SET IDENTITY_INSERT Reviews OFF;

    -- ========================================================
    -- 18. SHOPPING CARTS (giỏ hàng đang chờ)
    -- ========================================================
    SET IDENTITY_INSERT ShoppingCarts ON;

    INSERT INTO ShoppingCarts (CartID, UserID, ProductID, Quantity, AddedDate) VALUES
    -- customer1 (UserID=5)
    (1, 5, 2,  2, DATEADD(day,-1, GETUTCDATE())),  -- Sữa tươi 1L × 2
    (2, 5, 6,  4, DATEADD(day,-1, GETUTCDATE())),  -- Coca Cola × 4
    -- customer2 (UserID=6)
    (3, 6, 10, 10, GETUTCDATE()),                  -- Bút bi × 10 (mua cả hộp)
    (4, 6, 9,  5,  GETUTCDATE()),                  -- Vở 100T × 5
    -- customer3 (UserID=7)
    (5, 7, 13, 1,  DATEADD(day,-2, GETUTCDATE())), -- Kem đánh răng × 1
    (6, 7, 14, 2,  DATEADD(day,-2, GETUTCDATE())); -- Xà phòng Dove × 2

    SET IDENTITY_INSERT ShoppingCarts OFF;

    -- ========================================================
    -- 19. WISHLISTS (yêu thích)
    -- ========================================================
    SET IDENTITY_INSERT Wishlists ON;

    INSERT INTO Wishlists (WishlistID, UserID, ProductID, AddedDate) VALUES
    -- customer1
    (1, 5, 12, DATEADD(day,-7,GETUTCDATE())),  -- Dầu gội Clear
    (2, 5, 13, DATEADD(day,-7,GETUTCDATE())),  -- Kem đánh răng Colgate
    -- customer2
    (3, 6, 2,  DATEADD(day,-5,GETUTCDATE())),  -- Sữa tươi 1L
    (4, 6, 6,  DATEADD(day,-5,GETUTCDATE())),  -- Coca Cola
    -- customer3
    (5, 7, 8,  DATEADD(day,-3,GETUTCDATE())),  -- Vở 200 trang
    (6, 7, 10, DATEADD(day,-3,GETUTCDATE()));   -- Bút bi Thiên Long

    SET IDENTITY_INSERT Wishlists OFF;

    -- ========================================================
    -- HOÀN TẤT
    -- ========================================================
    COMMIT TRANSACTION;
    PRINT '';
    PRINT '======================================';
    PRINT 'Seed dữ liệu thành công!';
    PRINT '======================================';
    PRINT 'Dữ liệu đã insert:';
    PRINT '  - 8 Categories (3 cha + 5 con)';
    PRINT '  - 3 Suppliers';
    PRINT '  - 2 Warehouses';
    PRINT '  - 7 Users (1 Admin, 1 Management, 2 Staff, 3 Customers)';
    PRINT '  - 15 Products';
    PRINT '  - 15 ProductImages';
    PRINT '  - 15 Inventories';
    PRINT '  - 3 ImportReceipts + 15 ImportDetails';
    PRINT '  - 15 StockMovements';
    PRINT '  - 6 Orders + 19 OrderDetails';
    PRINT '  - 4 Payments';
    PRINT '  - 2 Promotions + 3 PromotionProducts';
    PRINT '  - 2 Coupons (FMART10, WELCOME15)';
    PRINT '  - 5 Reviews';
    PRINT '  - 6 ShoppingCarts';
    PRINT '  - 6 Wishlists';
    PRINT '======================================';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'LỖI khi seed dữ liệu: ' + ERROR_MESSAGE();
    THROW;
END CATCH
GO

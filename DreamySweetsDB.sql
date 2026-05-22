-- 1. TẠO DATABASE
IF DB_ID('DreamySweetsDB') IS NOT NULL
BEGIN
	DROP DATABASE DreamySweetsDB;
END;
GO
CREATE DATABASE DreamySweetsDB;
GO
USE DreamySweetsDB;
GO

CREATE TABLE AppRole (
    RoleID INT IDENTITY(1,1) NOT NULL,
    RoleName NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_AppRole PRIMARY KEY (RoleID)
);

CREATE TABLE AppUser (
    UserID INT IDENTITY(1,1) NOT NULL,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    FullName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    PhoneNumber NVARCHAR(20),
    Address NVARCHAR(255),
    Avatar NVARCHAR(255) DEFAULT 'avatar.jpg',
    IsActive BIT NOT NULL DEFAULT 1,
    RoleID INT NOT NULL,
    CreatedAt DATETIME2(0) DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_AppUser PRIMARY KEY (UserID)
);
ALTER TABLE AppUser
ADD CONSTRAINT FK_AppUser_AppRole FOREIGN KEY (RoleID) REFERENCES AppRole(RoleID);

CREATE TABLE CategoryGroup (
    GroupId INT IDENTITY(1,1) NOT NULL,
    GroupCode VARCHAR(40) NOT NULL UNIQUE,
    GroupName NVARCHAR(120) NOT NULL,
    SortOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CategoryGroup PRIMARY KEY (GroupId)
);

CREATE TABLE Category (
    CategoryId INT IDENTITY(1,1) NOT NULL,
    GroupId INT NOT NULL,
    CatSlug VARCHAR(60) NOT NULL UNIQUE,
    CatName NVARCHAR(120) NOT NULL,
    Description NVARCHAR(300) NULL,
    SortOrder INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Category PRIMARY KEY (CategoryId)
);
ALTER TABLE Category
ADD CONSTRAINT FK_Category_CategoryGroup FOREIGN KEY (GroupId) REFERENCES CategoryGroup(GroupId);

CREATE TABLE CustomerAddress (
    AddressId INT IDENTITY(1,1) NOT NULL,
    UserId INT NOT NULL,
    Line1 NVARCHAR(200) NOT NULL,
    Ward NVARCHAR(100) NULL,
    District NVARCHAR(100) NULL,
    Province NVARCHAR(100) NULL,
    Note NVARCHAR(200) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CustomerAddress PRIMARY KEY (AddressId)
);
ALTER TABLE CustomerAddress
ADD CONSTRAINT FK_CustomerAddress_AppUser FOREIGN KEY (UserId) REFERENCES AppUser(UserID);

CREATE TABLE Products (
    ProductId INT IDENTITY(1,1) NOT NULL,
	SKU VARCHAR(40) NOT NULL,
    ProdName NVARCHAR(200) NOT NULL,
    ProdSlug VARCHAR(200) NOT NULL UNIQUE,
    Description NVARCHAR(MAX) NULL,
    ReviewText NVARCHAR(200) NULL,
    Price DECIMAL(18, 0) NOT NULL,
    OriginalPrice DECIMAL(18, 0) NULL,
    StockQuantity INT NOT NULL DEFAULT 100,
    MainImage NVARCHAR(255) NULL,
    ReviewImage NVARCHAR(255) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Product PRIMARY KEY (ProductId)
);

CREATE TABLE Products_Category_Rel(
	ProductId INT NOT NULL,
	CategoryId INT NOT NULL,
	CONSTRAINT PK_Products_Category PRIMARY KEY (ProductId, CategoryId)
)
ALTER TABLE Products_Category_Rel
ADD CONSTRAINT FK_Rel_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId) 
ALTER TABLE Products_Category_Rel
ADD CONSTRAINT FK_Rel_Category FOREIGN KEY (CategoryId) REFERENCES Category(CategoryId)

CREATE TABLE ProductImage (
    ImageId INT IDENTITY(1,1) NOT NULL,
    ProductId INT NOT NULL,
    ImageUrl NVARCHAR(260) NOT NULL,
    CONSTRAINT PK_ProductImage PRIMARY KEY (ImageId)
);
ALTER TABLE ProductImage
ADD CONSTRAINT FK_ProductImage_Product FOREIGN KEY (ProductId) REFERENCES Products(ProductId)

CREATE TABLE Voucher (
    VoucherId INT IDENTITY(1,1) NOT NULL,
    VoucherCode VARCHAR(20) NOT NULL,
    DiscountValue DECIMAL(18, 0) NOT NULL, -- Có thể là số tiền (20000) hoặc số phần trăm (10)
    IsPercent BIT NOT NULL DEFAULT 0, -- 0: Giảm theo tiền mặt, 1: Giảm theo %
    MaxDiscountAmount DECIMAL(18, 0) NULL, -- Số tiền giảm tối đa (dành cho loại %)
    MinAmount DECIMAL(18, 0) DEFAULT 0, -- Đơn hàng tối thiểu để áp dụng
    ExpiryDate DATETIME2(0) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Voucher PRIMARY KEY (VoucherId)
);

CREATE TABLE Cart (
    CartId INT IDENTITY(1,1) NOT NULL,
    CartToken VARCHAR(64) NOT NULL UNIQUE,
    UserId INT NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Cart PRIMARY KEY (CartId)
);
ALTER TABLE Cart
ADD CONSTRAINT FK_Cart_AppUser FOREIGN KEY (UserId) REFERENCES AppUser(UserID);

CREATE TABLE CartItem (
    CartItemId INT IDENTITY(1,1) NOT NULL,
    CartId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18, 0) NOT NULL,
    Note NVARCHAR(200) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_CartItem PRIMARY KEY (CartItemId)
);
ALTER TABLE CartItem
ADD CONSTRAINT FK_CartItem_Cart FOREIGN KEY (CartId) REFERENCES Cart(CartId);
ALTER TABLE CartItem
ADD CONSTRAINT FK_CartItem_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId);
ALTER TABLE CartItem ADD CONSTRAINT UQ_Cart_Product UNIQUE (CartId, ProductId);

CREATE TABLE Orders (
    OrderId INT IDENTITY(1,1) NOT NULL,
    UserId INT NULL,
    CustomerName NVARCHAR(120) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    ShippingAddress NVARCHAR(255) NOT NULL,
    MessageCard NVARCHAR(240) NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận', 
	VoucherId INT NULL,
    TotalAmount DECIMAL(18, 0) NOT NULL,
    DiscountAmount DECIMAL(18, 0) DEFAULT 0,
    FinalAmount DECIMAL(18, 0) NOT NULL,
    Note NVARCHAR(500) NULL,
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Order PRIMARY KEY (OrderId)
);
ALTER TABLE Orders
ADD CONSTRAINT FK_Order_AppUser FOREIGN KEY (UserId) REFERENCES AppUser(UserID);
ALTER TABLE Orders 
ADD CONSTRAINT FK_Order_Voucher FOREIGN KEY (VoucherId) REFERENCES Voucher(VoucherId);

CREATE TABLE OrderDetail (
    OrderDetailId INT IDENTITY(1,1) NOT NULL,
    OrderId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL,
    CONSTRAINT PK_OrderDetail PRIMARY KEY (OrderDetailId)
);
ALTER TABLE OrderDetail
ADD CONSTRAINT FK_OrderDetail_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId);
ALTER TABLE OrderDetail
ADD CONSTRAINT FK_OrderDetail_Products FOREIGN KEY (ProductId) REFERENCES Products(ProductId);
ALTER TABLE OrderDetail ADD CONSTRAINT CHK_OrderDetail_Quantity CHECK (Quantity > 0);

CREATE TABLE Payment (
    PaymentId INT IDENTITY(1,1) NOT NULL,
    OrderId INT NOT NULL,
    PaymentMethod NVARCHAR(50) NOT NULL, -- Ví dụ: MoMo, VNPay, COD, Chuyển khoản
    Amount DECIMAL(18, 0) NOT NULL,      -- Số tiền thực tế đã thanh toán
    TransactionId VARCHAR(100) NULL,     -- Mã giao dịch từ bên thứ 3 (nếu có)
    Status NVARCHAR(50) NOT NULL DEFAULT N'Pending', -- Pending, Success, Failed
    CreatedAt DATETIME2(0) NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Payment PRIMARY KEY (PaymentId)
);

ALTER TABLE Payment
ADD CONSTRAINT FK_Payment_Orders FOREIGN KEY (OrderId) REFERENCES Orders(OrderId);

WHERE ProductId = 10;
DELETE FROM Products_Category_Rel;
SELECT * FROM Products_Category_Rel
DELETE FROM AppUser
DBCC CHECKIDENT ('AppUser', RESEED, 0);
SELECT * FROM CustomerAddress
DELETE FROM CustomerAddress
DBCC CHECKIDENT ('CustomerAddress', RESEED, 0);
DELETE FROM AppUser
DBCC CHECKIDENT ('AppUser', RESEED, 0);
SELECT * FROM Category
SELECT * FROM Products
UPDATE Products
SET ReviewImage = REPLACE(ReviewImage, '.jpg', '.png')
WHERE ReviewImage LIKE '%.jpg';
UPDATE Products
SET Price = OriginalPrice * 0.8
WHERE ProductId IN (
    SELECT ProductId 
    FROM Products_Category_Rel 
    WHERE CategoryId = 29
);

SELECT * FROM AppUser
SELECT * FROM Voucher
-- DATA
INSERT INTO AppRole (RoleName) VALUES (N'Admin');
INSERT INTO AppRole (RoleName) VALUES (N'Customer');
INSERT INTO AppRole (RoleName) VALUES (N'Staff');
GO

INSERT INTO AppUser (Username, PasswordHash, FullName, Email, PhoneNumber, Address, Avatar, RoleID)
VALUES ('admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2), N'Admin User', 'admin@dreamysweets.com', NULL, NULL, 'avatar.jpg', 1)
INSERT INTO AppUser (Username, PasswordHash, FullName, Email, PhoneNumber, Address, Avatar, RoleID)
VALUES ('thaolinh', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '123456'), 2), N'Nguyễn Thảo Linh', 'tlinh@gmail.com', '0932457567', N'23 Phan Văn Hân, Phường 19, Bình Thạnh, TP. Hồ Chí Minh', 'avatar.jpg', 2);
GO

INSERT INTO CategoryGroup (GroupCode, GroupName, SortOrder, IsActive)
VALUES ('category', N'Danh mục', 1, 1)
INSERT INTO CategoryGroup (GroupCode, GroupName, SortOrder, IsActive)
VALUES ('concept', N'Chủ đề', 2, 1)
INSERT INTO CategoryGroup (GroupCode, GroupName, SortOrder, IsActive)
VALUES ('flavor', N'Hương vị', 3, 1)
INSERT INTO CategoryGroup (GroupCode, GroupName, SortOrder, IsActive)
VALUES ('product-type', N'Loại sản phẩm', 4, 1)
INSERT INTO CategoryGroup (GroupCode, GroupName, SortOrder, IsActive)
VALUES ('status', N'Trạng thái', 5, 1)
GO

INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'sweetbox', N'Sweetbox', NULL, 1, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-mousse', N'Bánh Mousse', NULL, 2, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-donut', N'Bánh Donut', NULL, 3, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'tiramisu', N'Tiramisu', NULL, 4, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'cupcake', N'Cupcake', NULL, 5, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-kem', N'Bánh kem', NULL, 6, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-flan-gato', N'Bánh Flan Gato', NULL, 7, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-healthy', N'Bánh Healthy', NULL, 8, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'banh-nuong-banh-mi', N'Bánh nướng/Bánh mì', NULL, 9, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (1, 'drinks', N'Đồ uống', NULL, 10, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (2, 'birthday', N'Sinh nhật', NULL, 1, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (2, 'festival', N'Lễ hội', NULL, 2, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (2, 'party', N'Tiệc tùng', NULL, 3, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (2, 'daily', N'Thưởng thức hằng ngày', NULL, 4, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'strawberry', N'Dâu Tây', NULL, 1, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'blueberry', N'Việt Quất', NULL, 2, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'socola', N'Socola', NULL, 3, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'chocomint', N'Chocomint', NULL, 4, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'matcha', N'Matcha', NULL, 5, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'vanilla', N'Vani Truyền Thống', NULL, 6, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (3, 'cheese', N'Cheese', NULL, 7, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (4, 'sweet-pastries', N'Bánh ngọt', NULL, 1, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (4, 'savory-pastries', N'Bánh mặn', NULL, 2, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (4, 'beverages', N'Đồ uống', NULL, 3, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (5, 'new', N'NEW', NULL, 1, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (5, 'hot', N'HOT', NULL, 2, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (5, 'best-seller', N'BEST SELLER', NULL, 3, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (5, 'limited', N'LIMITED', NULL, 4, 1)
INSERT INTO Category (GroupId, CatSlug, CatName, Description, SortOrder, IsActive) 
VALUES (5, 'fast-sale', N'FAST SALE', NULL, 5, 1)
GO

INSERT INTO CustomerAddress (UserId, Line1, Ward, District, Province, Note)
VALUES (2, N'23 Phan Văn Hân', N'Phường 19', N'Bình Thạnh', N'TP. Hồ Chí Minh', N'Địa chỉ mặc định');

INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-001', N'Bánh Kem Dâu', 'banh-kem-dau',
N'Lớp cốt bánh bông lan mềm mại, xen kẽ kem tươi béo nhẹ, cùng những lát dâu tây tươi mọng nước. 
Kích thước: tiêu chuẩn ~ 18-20cm
Phụ kiện: Thiệp chúc mừng miễn phí, 1 dao cắt bánh, 1 bộ dĩa và muỗng, 10 nến nhỏ (hoặc nến số nếu bạn yêu cầu)
Bảo quản: Tránh ánh nắng, tránh nơi có nhiệt độ cao. Giữ lạnh liên tục và dùng hết trong 24 giờ.', 
N' Ngon tan chảy luôn đó! 💖',
75000, 75000, 'Product-1.jpg', 'Anime-1.png', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-002', N'Cupcake Dâu', 'cupcake-dau', 
N'Chiếc Cupcake nhỏ xinh với cốt bánh vani xốp mịn, ẩn giấu nhân mứt dâu chua ngọt bên trong. Phủ bên trên là lớp kem bơ dâu tây hồng phấn và một trái dâu tươi căng mọng. 
Số lượng: Set 1 cái 
Phụ kiện: Hộp đựng xinh xắn, nến nhỏ (nếu là quà tặng)
Bảo quản: Ngon nhất khi dùng lạnh. Giữ lạnh trong ngăn mát và sử dụng tốt nhất trong vòng 2 ngày.', 
N'"Best Seller" đó! Thử ngay! ✨',
35000, 35000, 'Product-2.jpg', 'Anime-2.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-003', N'Matcha Latte Nóng', 'matcha-latte-nong', 
N'Sự kết hợp hoàn hảo giữa bột trà xanh chuẩn Nhật Bản và sữa tươi thanh trùng đánh nóng mịn màng. 
Dung tích: 250ml. 
Phụ kiện: Tặng kèm 1 bánh quy bơ nhỏ. 
Bảo quản: Thưởng thức ngay khi còn nóng để cảm nhận trọn vẹn hương vị.',
N'Một ly cho buổi chiều "chill"! 🍵',
55000, 55000, 'Product-3.jpg', 'Anime-3.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-004', N'Macaron Pastel', 'macaron-pastel', 
N'Những chiếc bánh Macaron nhỏ xinh với màu sắc Pastel dịu mắt, lớp vỏ giòn tan hòa quyện cùng nhân kem tan chảy. 
Số lượng: Set 6 cái (đủ màu). 
Phụ kiện: Hộp quà thắt nơ lụa cao cấp. 
Bảo quản: Giữ lạnh để lớp nhân kem luôn mềm mịn, dùng trong 3-5 ngày.',
N'Nhỏ xinh mà ngon lắm nha! 🌈',
60000, 60000, 'Product-4.jpg', 'Anime-4.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-005', N'Tiramisu Socola', 'tiramisu-socola', 
N'Sự kết hợp hoàn hảo giữa lớp kem Mascarpone béo ngậy và hương vị socola đặc trưng. Cốt bánh mềm mại, thấm đẫm cà phê, phủ thêm lớp bột cacao mịn màng bên trên. 
Phụ kiện: Muỗng gỗ, hộp quà thắt nơ. 
Bảo quản: Luôn giữ lạnh, sử dụng tốt nhất trong 24h.', 
N'Vị socola đắng nhẹ, béo thơm cực kỳ! 🍫',
65000, 65000, 'Product-5.jpg', 'Anime-5.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-006', N'Donut Dâu', 'donut-dau', 
N'Bánh Donut nướng mềm mại, phủ lớp socola dâu hồng pastel và hạt cốm ngọt ngào. 
Số lượng: 1 chiếc. 
Bảo quản: Nơi khô ráo hoặc ngăn mát, dùng trong 24h.',
N'Vừa xinh vừa ngon, yêu cực! 🍓💖',
25000, 25000, 'Product-6.jpg', 'Anime-6.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-007', N'Croissant Bơ Tỏi', 'croissant-bo-toi', 
N'Bánh sừng bò giòn tan với lớp sốt bơ tỏi thơm lừng và lá thơm truyền thống. 
Số lượng: 1 chiếc. 
Bảo quản: Dùng ngon nhất khi còn ấm hoặc trong 24h.',
N'Thơm nức mũi, vỏ bánh giòn rụm luôn! 🥐',
35000, 35000, 'Product-7.jpg', 'Anime-7.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-008', N'Pate Chaud (Pateso)', 'pate-chaud', 
N'Lớp vỏ nghìn lớp giòn tan bao bọc nhân thịt băm và pate gan béo ngậy, đậm đà. 
Số lượng: 1 chiếc. 
Bảo quản: Dùng nóng để cảm nhận độ giòn của vỏ bánh.', 
N'Nhân thịt đậm đà, vỏ bánh giòn tan, mê lắm! 🥧✨',
28000, 28000, 'Product-8.jpg', 'Anime-8.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-009', N'Trà Dâu', 'tra-dau', 
N'Cốt trà thanh nhẹ ủ lạnh hòa quyện cùng dâu tây tươi mọng và mứt dâu ngọt dịu. 
Dung tích: 500ml. 
Bảo quản: Thưởng thức cùng đá viên trong ngày.', 
N'Vị chua ngọt bùng nổ, cực kỳ sảng khoái! 🍓✨',
42000, 42000, 'Product-9.jpg', 'Anime-9.jpg', 1)
INSERT INTO Products(SKU, ProdName, ProdSlug, Description, ReviewText, Price, OriginalPrice, MainImage, ReviewImage, IsActive)
VALUES ('SW-010', N'Cacao Nóng', 'cacao-nong', 
N'Cacao nguyên chất hòa quyện cùng sữa nóng và lớp bọt kem mịn màng. 
Dung tích: 250ml. 
Bảo quản: Thưởng thức ngay khi còn nóng để cảm nhận vị béo.',
N'Đậm vị cacao, ngọt ngào và ấm áp cực kỳ! ☕',
38000, 38000, 'Product-10.jpg', 'Anime-10.jpg', 1)

-- REL
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (1, 6), (1, 15), (1, 26), (1, 29), (1, 22);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (2, 5), (2, 15), (2, 25), (2, 29), (2, 22);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (3, 10), (3, 19), (3, 26), (3, 24);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (4, 22), (4, 25);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (5, 4), (5, 17), (5, 26), (5, 22);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (6, 3), (6, 15), (6, 29), (6, 25), (6, 22);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (7, 9), (7, 23), (7, 21), (7, 29), (7, 25);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (8, 9), (8, 23), (8, 27), (8, 29), (8, 26);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (9, 10), (9, 15), (9, 26), (9, 29), (9, 25), (9, 24);
INSERT INTO Products_Category_Rel (ProductId, CategoryId) VALUES (10, 10), (10, 17), (10, 25), (10, 24);
GO

-----------------------------------
-- Product Image
----------------------------------
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (1, 'P1_sub1.jpg'), (1, 'P1_sub2.jpg'), (1, 'P1_sub3.jpg'), (1, 'P1_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (2, 'P2_sub1.jpg'), (2, 'P2_sub2.jpg'), (2, 'P2_sub3.jpg'), (2, 'P2_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (3, 'P3_sub1.jpg'), (3, 'P3_sub2.jpg'), (3, 'P3_sub3.jpg'), (3, 'P3_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (4, 'P4_sub1.jpg'), (4, 'P4_sub2.jpg'), (4, 'P4_sub3.jpg'), (4, 'P4_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (5, 'P5_sub1.jpg'), (5, 'P5_sub2.jpg'), (5, 'P5_sub3.jpg'), (5, 'P5_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (6, 'P6_sub1.jpg'), (6, 'P6_sub2.jpg'), (6, 'P6_sub3.jpg'), (6, 'P6_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (7, 'P7_sub1.jpg'), (7, 'P7_sub2.jpg'), (7, 'P7_sub3.jpg'), (7, 'P7_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (8, 'P8_sub1.jpg'), (8, 'P8_sub2.jpg'), (8, 'P8_sub3.jpg'), (8, 'P8_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (9, 'P9_sub1.jpg'), (9, 'P9_sub2.jpg'), (9, 'P9_sub3.jpg'), (9, 'P9_sub4.jpg')
INSERT INTO ProductImage (ProductId, ImageUrl) VALUES (10, 'P10_sub1.jpg'), (10, 'P10_sub2.jpg'), (10, 'P10_sub3.jpg'), (10, 'P10_sub4.jpg')

-----------------------------
-- Voucher
-----------------------------
-- 1. Mã chào mừng khách mới (Giảm 10%, tối đa 50k)
INSERT INTO Voucher (VoucherCode, DiscountValue, IsPercent, MaxDiscountAmount, MinAmount, ExpiryDate, IsActive, CreatedAt, UpdatedAt)
VALUES ('WELCOME2025', 10, 1, 50000, 50000, '2025-12-31 23:59:59', 1, SYSUTCDATETIME(), SYSUTCDATETIME());
-- 2. Mã Sale 11/11 (Giảm 50.000 VNĐ thẳng vào đơn - Đã tắt)
INSERT INTO Voucher (VoucherCode, DiscountValue, IsPercent, MinAmount, ExpiryDate, IsActive, CreatedAt, UpdatedAt)
VALUES ('SALE1111', 50000, 0, 200000, '2025-11-15 00:00:00', 0, '2025-11-01 08:00:00', '2025-11-15 00:00:00');
-- 3. Mã giảm phí vận chuyển (Giảm 15.000 VNĐ - Đang hoạt động)
INSERT INTO Voucher (VoucherCode, DiscountValue, IsPercent, MinAmount, ExpiryDate, IsActive, CreatedAt, UpdatedAt)
VALUES ('FREESHIP', 15000, 0, 100000, '2025-12-31 23:59:59', 1, SYSUTCDATETIME(), SYSUTCDATETIME());
-- 4. Mã đặc biệt dịp Noel (Giảm mạnh 20%, tối đa 100k)
INSERT INTO Voucher (VoucherCode, DiscountValue, IsPercent, MaxDiscountAmount, MinAmount, ExpiryDate, IsActive, CreatedAt, UpdatedAt)
VALUES ('NOEL2025', 20, 1, 100000, 150000, '2025-12-26 00:00:00', 1, SYSUTCDATETIME(), SYSUTCDATETIME());
# RepairCenter — Dữ liệu mẫu cho SQL Server

Trong SSMS, chọn một database trống rồi chạy toàn bộ khối SQL bên dưới một lần. Dữ liệu chỉ dùng để thử ứng dụng. Các khoản tiền tính bằng đồng Việt Nam.

```sql
-- 1. Tài khoản nhân viên và quyền sử dụng

CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    UserName VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName NVARCHAR(100) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.Roles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);

CREATE TABLE dbo.Permissions (
    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
    PermissionCode VARCHAR(50) NOT NULL UNIQUE,
    PermissionName NVARCHAR(100) NOT NULL
);

CREATE TABLE dbo.UserRoles (
    UserId INT NOT NULL REFERENCES dbo.Users(UserId),
    RoleId INT NOT NULL REFERENCES dbo.Roles(RoleId),
    PRIMARY KEY (UserId, RoleId)
);

CREATE TABLE dbo.RolePermissions (
    RoleId INT NOT NULL REFERENCES dbo.Roles(RoleId),
    PermissionId INT NOT NULL REFERENCES dbo.Permissions(PermissionId),
    PRIMARY KEY (RoleId, PermissionId)
);

CREATE TABLE dbo.Technicians (
    TechnicianId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL UNIQUE REFERENCES dbo.Users(UserId),
    Specialty NVARCHAR(150) NOT NULL
);

-- PasswordHash dùng định dạng của PasswordHasher trong ASP.NET Core Identity.
INSERT INTO dbo.Users (UserName, PasswordHash, FullName, IsActive)
VALUES
    ('minhanh',   'AQAAAAIAAYagAAAAEDmGe9ybuKiZ6F1PK8JwNZnxHwA/oqVK4cGO5QCKjMvM4jbl9EwJqBNC7SgWrbgzDw==', N'Trần Minh Anh', 1),
    ('minhkhang', 'AQAAAAIAAYagAAAAEP1c8ZQEqSs8f1kRO+KDx0W8TszCNNVDNiu0jjENRVoGvhc1jeKtSIS5V+XbGGflZQ==', N'Lê Minh Khang', 1),
    ('hainam',    'AQAAAAIAAYagAAAAEDoUNRfaCouP2t9v+3io02a1v7sb7sUuwKast2kKy81CM0AWNAC3yIlgs61uBgBXhA==', N'Nguyễn Hải Nam', 1),
    ('thungan',   'AQAAAAIAAYagAAAAEB/P3L+IGZLoYrMUKPZ53ZfLwkQ/bJSldN06kvI0OjxQ88PAsek54+6fELTymVH30A==', N'Phạm Thu Ngân', 1),
    ('baoquan',   'AQAAAAIAAYagAAAAENP6D/mZ3m+lOmhWG9HeBfodO54wnDwKLeWP02DK0uFkGkcA8lk0vt6Jn5f1EnmhQA==', N'Võ Bảo Quân', 1);

INSERT INTO dbo.Roles (RoleName)
VALUES (N'Tiếp nhận'), (N'Điều phối'), (N'Kỹ thuật viên'), (N'Thu ngân'), (N'Quản lý');

INSERT INTO dbo.Permissions (PermissionCode, PermissionName)
VALUES
    ('KhachHang',   N'Khách hàng'),
    ('ThietBi',     N'Thiết bị'),
    ('PhieuDichVu', N'Phiếu dịch vụ'),
    ('PhanCong',    N'Phân công'),
    ('ViecCuaToi',  N'Việc của tôi'),
    ('ChanDoan',    N'Ghi chẩn đoán'),
    ('BaoGia',      N'Lập báo giá'),
    ('ThanhToan',   N'Thu tiền'),
    ('BanGiao',     N'Bàn giao thiết bị');

INSERT INTO dbo.UserRoles (UserId, RoleId)
VALUES (1, 1), (2, 2), (2, 5), (3, 3), (4, 4), (5, 3);

INSERT INTO dbo.RolePermissions (RoleId, PermissionId)
VALUES
    (1, 1), (1, 2), (1, 3), (1, 7), (1, 8), (1, 9),
    (2, 3), (2, 4),
    (3, 2), (3, 3), (3, 5), (3, 6),
    (4, 3), (4, 8), (4, 9),
    (5, 1), (5, 2), (5, 3), (5, 4), (5, 5), (5, 6), (5, 7), (5, 8), (5, 9);

INSERT INTO dbo.Technicians (UserId, Specialty)
VALUES (3, N'Phần cứng laptop'), (5, N'Điện thoại và máy tính bảng');

-- 2. Khách hàng và thiết bị

CREATE TABLE dbo.Customers (
    CustomerId INT IDENTITY(1,1) PRIMARY KEY,
    CustomerCode VARCHAR(20) NOT NULL UNIQUE,
    CustomerName NVARCHAR(150) NOT NULL,
    CustomerType NVARCHAR(20) NOT NULL CHECK (CustomerType IN (N'Cá nhân', N'Doanh nghiệp')),
    Phone VARCHAR(20) NOT NULL,
    Email NVARCHAR(254),
    Address NVARCHAR(250),
    Notes NVARCHAR(500),
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.DeviceTypes (
    DeviceTypeId INT IDENTITY(1,1) PRIMARY KEY,
    TypeName NVARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE dbo.Brands (
    BrandId INT IDENTITY(1,1) PRIMARY KEY,
    BrandName NVARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE dbo.CustomerDevices (
    DeviceId INT IDENTITY(1,1) PRIMARY KEY,
    DeviceCode VARCHAR(20) NOT NULL UNIQUE,
    CustomerId INT NOT NULL REFERENCES dbo.Customers(CustomerId),
    DeviceTypeId INT NOT NULL REFERENCES dbo.DeviceTypes(DeviceTypeId),
    BrandId INT NOT NULL REFERENCES dbo.Brands(BrandId),
    Model NVARCHAR(100) NOT NULL,
    SerialNumber VARCHAR(100),
    PurchaseDate DATE,
    ManufacturerWarrantyEnd DATE,
    DeviceCondition VARCHAR(20) NOT NULL
        CHECK (DeviceCondition IN ('AtCenter', 'UnderRepair', 'Operational', 'Returned', 'Retired')),
    Notes NVARCHAR(500),
    UNIQUE (DeviceId, CustomerId),
    CHECK (ManufacturerWarrantyEnd >= PurchaseDate)
);

INSERT INTO dbo.Customers (CustomerCode, CustomerName, CustomerType, Phone, Email, Address)
VALUES
    ('KH001', N'Nguyễn Văn An',    N'Cá nhân',      '0900000001', 'an@example.com',    N'Quận 1, TP.HCM'),
    ('KH002', N'Trần Thị Bình',   N'Cá nhân',      '0900000002', 'binh@example.com',  N'Quận 3, TP.HCM'),
    ('KH003', N'Lê Minh Cường',   N'Cá nhân',      '0900000003', 'cuong@example.com', N'Thủ Đức, TP.HCM'),
    ('KH004', N'Phạm Thu Hà',     N'Cá nhân',      '0900000004', NULL,                N'Quận 5, TP.HCM'),
    ('KH005', N'Công ty Hòa Phát', N'Doanh nghiệp', '02800000005', 'it@example.com',    N'Quận 7, TP.HCM'),
    ('KH006', N'Lý Bảo Nam',      N'Cá nhân',      '0900000006', NULL,                N'Bình Thạnh, TP.HCM'),
    ('KH007', N'Đỗ Trúc Linh',    N'Cá nhân',      '0900000007', 'linh@example.com',  N'Gò Vấp, TP.HCM');

INSERT INTO dbo.DeviceTypes (TypeName)
VALUES (N'Laptop'), (N'Điện thoại'), (N'Máy tính bảng');

INSERT INTO dbo.Brands (BrandName)
VALUES (N'Dell'), (N'Apple'), (N'Lenovo'), (N'HP'), (N'Samsung'), (N'ASUS');

-- KH001 có hai thiết bị để thử lọc danh sách theo khách hàng.
INSERT INTO dbo.CustomerDevices
    (DeviceCode, CustomerId, DeviceTypeId, BrandId, Model, SerialNumber,
     PurchaseDate, ManufacturerWarrantyEnd, DeviceCondition)
VALUES
    ('TB001', 1, 1, 1, N'Inspiron 15',    'DL15-0001', '20240412', '20250412', 'Returned'),
    ('TB002', 2, 2, 2, N'iPhone 13',      'IP13-0002', '20230514', '20240514', 'AtCenter'),
    ('TB003', 3, 1, 3, N'ThinkPad T14',   'T14-0003',  '20240102', '20250102', 'UnderRepair'),
    ('TB004', 4, 3, 2, N'iPad Air 5',     NULL,        NULL,       NULL,       'AtCenter'),
    ('TB005', 5, 1, 4, N'ProBook 440',    'HP44-0005', '20240908', '20250908', 'AtCenter'),
    ('TB006', 6, 2, 5, N'Galaxy S23',     'S23-0006',  '20231012', '20241012', 'Returned'),
    ('TB007', 7, 1, 2, N'MacBook Air M1', 'MBA-0007',  '20220520', '20230520', 'AtCenter'),
    ('TB008', 1, 1, 6, N'Vivobook 14',    'AS14-0008', NULL,       NULL,       'AtCenter');

-- 3. Danh mục dịch vụ và linh kiện

CREATE TABLE dbo.Services (
    ServiceId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceName NVARCHAR(150) NOT NULL UNIQUE,
    UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0)
);

CREATE TABLE dbo.Parts (
    PartId INT IDENTITY(1,1) PRIMARY KEY,
    PartCode VARCHAR(20) NOT NULL UNIQUE,
    PartName NVARCHAR(150) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0)
);

INSERT INTO dbo.Services (ServiceName, UnitPrice)
VALUES
    (N'Công thay và kiểm tra', 150000),
    (N'Vệ sinh và bảo trì điện thoại', 200000),
    (N'Vệ sinh quạt và thay keo tản nhiệt', 250000);

INSERT INTO dbo.Parts (PartCode, PartName, UnitPrice)
VALUES
    ('LK001', N'Jack nguồn Dell Inspiron 15', 350000),
    ('LK002', N'Bàn phím ThinkPad T14',       650000),
    ('LK003', N'Ổ SSD 512 GB',               850000),
    ('LK004', N'Pin MacBook Air M1',         1450000),
    ('LK005', N'Màn hình iPad Air 5',        2250000);

-- 4. Tiếp nhận và lịch sử phiếu dịch vụ

CREATE TABLE dbo.ServiceOrders (
    ServiceOrderId INT IDENTITY(1,1) PRIMARY KEY,
    OrderCode VARCHAR(20) NOT NULL UNIQUE,
    CustomerId INT NOT NULL REFERENCES dbo.Customers(CustomerId),
    DeviceId INT NOT NULL,
    ReceivedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    ReceivedAt DATETIME2(0) NOT NULL,
    DueDate DATE NOT NULL,
    ServiceType NVARCHAR(30) NOT NULL,
    Priority NVARCHAR(20) NOT NULL DEFAULT N'Bình thường',
    ReportedIssue NVARCHAR(500) NOT NULL,
    Appearance NVARCHAR(300),
    Accessories NVARCHAR(300),
    Status VARCHAR(40) NOT NULL,
    FinalAmount DECIMAL(18,2) CHECK (FinalAmount >= 0),
    FOREIGN KEY (DeviceId, CustomerId) REFERENCES dbo.CustomerDevices(DeviceId, CustomerId),
    CHECK (DueDate >= CAST(ReceivedAt AS DATE))
);

CREATE TABLE dbo.ServiceOrderAttachments (
    AttachmentId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    FileName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(250),
    UploadedAt DATETIME2(0) NOT NULL
);

CREATE TABLE dbo.ServiceOrderStatusHistory (
    HistoryId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    Status VARCHAR(40) NOT NULL,
    ChangedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    ChangedAt DATETIME2(0) NOT NULL
);

-- SC001 đã bàn giao. Các phiếu khác minh họa các bước trước khi trả máy.
INSERT INTO dbo.ServiceOrders
    (OrderCode, CustomerId, DeviceId, ReceivedBy, ReceivedAt, DueDate, ServiceType,
     ReportedIssue, Appearance, Accessories, Status, FinalAmount)
VALUES
    ('SC001', 1, 1, 1, '2026-12-18T08:30:00', '20261219', N'Sửa chữa',
     N'Máy không lên nguồn khi cắm sạc.', N'Trầy nhẹ ở mặt dưới', N'01 bộ sạc Dell 65 W', 'HandedOver', 500000),
    ('SC002', 3, 3, 1, '2026-12-17T08:00:00', '20261218', N'Sửa chữa',
     N'Liệt phím Enter.', N'Vỏ máy còn nguyên', N'01 bộ sạc', 'InProgress', NULL),
    ('SC003', 5, 5, 1, '2026-12-18T09:00:00', '20261220', N'Sửa chữa',
     N'Máy khởi động chậm.', N'Vỏ máy còn nguyên', NULL, 'WaitingCustomerApproval', NULL),
    ('SC004', 7, 7, 1, '2026-12-15T09:00:00', '20261217', N'Sửa chữa',
     N'Pin nhanh hết.', N'Móp góc trái', N'01 túi chống sốc', 'WaitingParts', NULL),
    ('SC005', 6, 6, 1, '2026-12-16T08:00:00', '20261216', N'Bảo trì',
     N'Vệ sinh máy định kỳ.', N'Bụi ở cổng sạc', N'01 ốp lưng', 'HandedOver', 200000),
    ('SC006', 4, 4, 1, '2026-12-18T10:00:00', '20261220', N'Sửa chữa',
     N'Màn hình có sọc.', N'Nứt cạnh dưới', NULL, 'CustomerDeclined', NULL),
    ('SC007', 2, 2, 1, '2026-12-18T14:00:00', '20261221', N'Sửa chữa',
     N'Không nhận sạc.', N'Trầy nắp lưng', N'01 cáp sạc', 'Received', NULL),
    ('SC008', 1, 8, 1, '2026-12-18T11:00:00', '20261219', N'Bảo trì',
     N'Quạt kêu to.', N'Bụi ở khe gió', N'01 bộ sạc ASUS', 'Approved', NULL);

INSERT INTO dbo.ServiceOrderAttachments (ServiceOrderId, FileName, Description, UploadedAt)
VALUES
    (1, N'SC001-mat-duoi.jpg', N'Vết trầy ở mặt dưới khi tiếp nhận', '2026-12-18T08:31:00'),
    (6, N'SC006-man-hinh.jpg', N'Màn hình có sọc và nứt cạnh dưới', '2026-12-18T10:01:00');

INSERT INTO dbo.ServiceOrderStatusHistory (ServiceOrderId, Status, ChangedBy, ChangedAt)
VALUES
    (1, 'Received',                1, '2026-12-18T08:30:00'),
    (1, 'Diagnosing',              3, '2026-12-18T08:45:00'),
    (1, 'WaitingCustomerApproval', 1, '2026-12-18T09:30:00'),
    (1, 'Approved',                1, '2026-12-18T09:45:00'),
    (1, 'Assigned',                2, '2026-12-18T10:00:00'),
    (1, 'InProgress',              3, '2026-12-18T10:15:00'),
    (1, 'QualityCheck',            3, '2026-12-18T11:00:00'),
    (1, 'ReadyForPickup',          2, '2026-12-18T11:15:00'),
    (1, 'HandedOver',              1, '2026-12-18T14:20:00'),
    (2, 'Received',                1, '2026-12-17T08:00:00'),
    (2, 'Diagnosing',              3, '2026-12-17T08:10:00'),
    (2, 'WaitingCustomerApproval', 1, '2026-12-17T08:45:00'),
    (2, 'Approved',                1, '2026-12-17T09:00:00'),
    (2, 'Assigned',                2, '2026-12-17T09:10:00'),
    (2, 'InProgress',              3, '2026-12-17T09:15:00'),
    (3, 'Received',                1, '2026-12-18T09:00:00'),
    (3, 'Diagnosing',              3, '2026-12-18T11:20:00'),
    (3, 'WaitingCustomerApproval', 1, '2026-12-18T12:00:00'),
    (4, 'Received',                1, '2026-12-15T09:00:00'),
    (4, 'Diagnosing',              3, '2026-12-15T09:10:00'),
    (4, 'WaitingCustomerApproval', 1, '2026-12-15T10:00:00'),
    (4, 'Approved',                1, '2026-12-15T10:15:00'),
    (4, 'Assigned',                2, '2026-12-15T10:30:00'),
    (4, 'WaitingParts',            3, '2026-12-15T10:45:00'),
    (5, 'Received',                1, '2026-12-16T08:00:00'),
    (5, 'Diagnosing',              5, '2026-12-16T08:10:00'),
    (5, 'WaitingCustomerApproval', 1, '2026-12-16T08:30:00'),
    (5, 'Approved',                1, '2026-12-16T08:35:00'),
    (5, 'Assigned',                2, '2026-12-16T08:40:00'),
    (5, 'InProgress',              5, '2026-12-16T09:00:00'),
    (5, 'QualityCheck',            5, '2026-12-16T09:45:00'),
    (5, 'ReadyForPickup',          2, '2026-12-16T10:00:00'),
    (5, 'HandedOver',              1, '2026-12-16T10:30:00'),
    (6, 'Received',                1, '2026-12-18T10:00:00'),
    (6, 'Diagnosing',              5, '2026-12-18T10:10:00'),
    (6, 'WaitingCustomerApproval', 1, '2026-12-18T10:40:00'),
    (6, 'CustomerDeclined',        1, '2026-12-18T10:55:00'),
    (7, 'Received',                1, '2026-12-18T14:00:00'),
    (8, 'Received',                1, '2026-12-18T11:00:00'),
    (8, 'Diagnosing',              3, '2026-12-18T13:00:00'),
    (8, 'WaitingCustomerApproval', 1, '2026-12-18T13:25:00'),
    (8, 'Approved',                1, '2026-12-18T13:45:00');

-- 5. Chẩn đoán, phiên bản báo giá và phản hồi của khách

CREATE TABLE dbo.Diagnoses (
    DiagnosisId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    TechnicianId INT NOT NULL REFERENCES dbo.Technicians(TechnicianId),
    DiagnosedAt DATETIME2(0) NOT NULL,
    Findings NVARCHAR(500) NOT NULL,
    ProposedSolution NVARCHAR(500) NOT NULL,
    NeedsParts BIT NOT NULL
);

CREATE TABLE dbo.Quotations (
    QuotationId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    VersionNo INT NOT NULL CHECK (VersionNo > 0),
    CreatedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    CreatedAt DATETIME2(0) NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL CHECK (TotalAmount >= 0),
    UNIQUE (ServiceOrderId, VersionNo)
);

CREATE TABLE dbo.QuotationItems (
    QuotationItemId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL REFERENCES dbo.Quotations(QuotationId),
    ServiceId INT REFERENCES dbo.Services(ServiceId),
    PartId INT REFERENCES dbo.Parts(PartId),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0),
    CHECK ((ServiceId IS NOT NULL AND PartId IS NULL)
        OR (ServiceId IS NULL AND PartId IS NOT NULL))
);

-- Mỗi phiên bản có tối đa một phản hồi. Chưa có dòng tương ứng nghĩa là đang chờ duyệt.
CREATE TABLE dbo.CustomerApprovals (
    ApprovalId INT IDENTITY(1,1) PRIMARY KEY,
    QuotationId INT NOT NULL UNIQUE REFERENCES dbo.Quotations(QuotationId),
    IsApproved BIT NOT NULL,
    RespondedAt DATETIME2(0) NOT NULL,
    RecordedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    Notes NVARCHAR(300)
);

INSERT INTO dbo.Diagnoses
    (ServiceOrderId, TechnicianId, DiagnosedAt, Findings, ProposedSolution, NeedsParts)
VALUES
    (1, 1, '2026-12-18T09:15:00', N'Jack nguồn tiếp xúc kém, bộ sạc tốt.', N'Thay jack nguồn và kiểm tra sạc.', 1),
    (2, 1, '2026-12-17T08:35:00', N'Hỏng mạch bàn phím.', N'Thay bàn phím.', 1),
    (3, 1, '2026-12-18T11:50:00', N'Ổ SSD báo lỗi đọc.', N'Thay SSD 512 GB.', 1),
    (4, 1, '2026-12-15T09:50:00', N'Pin đã chai.', N'Thay pin.', 1),
    (5, 2, '2026-12-16T08:20:00', N'Cổng sạc và loa bám bụi.', N'Vệ sinh máy và kiểm tra loa.', 0),
    (6, 2, '2026-12-18T10:30:00', N'Tấm nền bị hỏng.', N'Thay màn hình.', 1),
    (8, 1, '2026-12-18T13:15:00', N'Quạt bám bụi, keo tản nhiệt khô.', N'Vệ sinh quạt và thay keo.', 0);

INSERT INTO dbo.Quotations (ServiceOrderId, VersionNo, CreatedBy, CreatedAt, TotalAmount)
VALUES
    (1, 1, 1, '2026-12-18T09:30:00',  500000),
    (2, 1, 1, '2026-12-17T08:45:00',  800000),
    (3, 1, 1, '2026-12-18T12:00:00', 1000000),
    (4, 1, 1, '2026-12-15T10:00:00', 1600000),
    (5, 1, 1, '2026-12-16T08:30:00',  200000),
    (6, 1, 1, '2026-12-18T10:40:00', 2400000),
    (8, 1, 1, '2026-12-18T13:25:00',  250000),
    (3, 2, 1, '2026-12-18T14:00:00',  950000);

INSERT INTO dbo.QuotationItems (QuotationId, ServiceId, PartId, Quantity, UnitPrice)
VALUES
    (1, NULL, 1, 1, 350000),  (1, 1, NULL, 1, 150000),
    (2, NULL, 2, 1, 650000),  (2, 1, NULL, 1, 150000),
    (3, NULL, 3, 1, 850000),  (3, 1, NULL, 1, 150000),
    (4, NULL, 4, 1, 1450000), (4, 1, NULL, 1, 150000),
    (5, 2, NULL, 1, 200000),
    (6, NULL, 5, 1, 2250000), (6, 1, NULL, 1, 150000),
    (7, 3, NULL, 1, 250000),
    (8, NULL, 3, 1, 850000),  (8, 1, NULL, 1, 100000);

INSERT INTO dbo.CustomerApprovals (QuotationId, IsApproved, RespondedAt, RecordedBy, Notes)
VALUES
    (1, 1, '2026-12-18T09:45:00', 1, N'Khách đồng ý qua điện thoại.'),
    (2, 1, '2026-12-17T09:00:00', 1, N'Khách đồng ý thay bàn phím.'),
    (3, 0, '2026-12-18T13:30:00', 1, N'Khách đề nghị giảm tiền công, chờ báo giá lần hai.'),
    (4, 1, '2026-12-15T10:15:00', 1, N'Khách đồng ý chờ đặt pin.'),
    (5, 1, '2026-12-16T08:35:00', 1, N'Xác nhận tại quầy.'),
    (6, 0, '2026-12-18T10:55:00', 1, N'Khách từ chối thay màn hình.'),
    (7, 1, '2026-12-18T13:45:00', 1, N'Khách đồng ý bảo trì.');

-- 6. Phân công, nhật ký sửa chữa và vật tư thực tế

CREATE TABLE dbo.WorkAssignments (
    AssignmentId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    TechnicianId INT NOT NULL REFERENCES dbo.Technicians(TechnicianId),
    AssignedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    AssignedAt DATETIME2(0) NOT NULL,
    DueDate DATE NOT NULL,
    IsPrimary BIT NOT NULL DEFAULT 1,
    TaskName NVARCHAR(200) NOT NULL,
    Status VARCHAR(30) NOT NULL,
    UNIQUE (AssignmentId, ServiceOrderId),
    CHECK (DueDate >= CAST(AssignedAt AS DATE))
);

CREATE TABLE dbo.RepairLogs (
    RepairLogId INT IDENTITY(1,1) PRIMARY KEY,
    AssignmentId INT NOT NULL,
    ServiceOrderId INT NOT NULL,
    StartedAt DATETIME2(0) NOT NULL,
    EndedAt DATETIME2(0),
    WorkDone NVARCHAR(500) NOT NULL,
    Result NVARCHAR(500),
    Status VARCHAR(40) NOT NULL,
    FOREIGN KEY (AssignmentId, ServiceOrderId) REFERENCES dbo.WorkAssignments(AssignmentId, ServiceOrderId),
    CHECK (EndedAt >= StartedAt)
);

CREATE TABLE dbo.PartUsage (
    PartUsageId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    PartId INT NOT NULL REFERENCES dbo.Parts(PartId),
    TechnicianId INT NOT NULL REFERENCES dbo.Technicians(TechnicianId),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice DECIMAL(18,2) NOT NULL CHECK (UnitPrice >= 0),
    UsedAt DATETIME2(0) NOT NULL
);

INSERT INTO dbo.WorkAssignments
    (ServiceOrderId, TechnicianId, AssignedBy, AssignedAt, DueDate, TaskName, Status)
VALUES
    (1, 1, 2, '2026-12-18T10:00:00', '20261219', N'Thay jack nguồn', 'Completed'),
    (2, 1, 2, '2026-12-17T09:10:00', '20261218', N'Thay bàn phím', 'InProgress'),
    (4, 1, 2, '2026-12-15T10:30:00', '20261217', N'Thay pin', 'WaitingParts'),
    (5, 2, 2, '2026-12-16T08:40:00', '20261216', N'Vệ sinh điện thoại', 'Completed');

INSERT INTO dbo.RepairLogs
    (AssignmentId, ServiceOrderId, StartedAt, EndedAt, WorkDone, Result, Status)
VALUES
    (1, 1, '2026-12-18T10:15:00', '2026-12-18T11:00:00',
     N'Thay jack nguồn và lắp lại máy.', N'Máy lên nguồn, nhận sạc ổn định.', 'QualityCheck'),
    (2, 2, '2026-12-17T09:15:00', '2026-12-17T09:40:00',
     N'Tháo bàn phím cũ.', N'Đã kiểm tra đầu nối.', 'InProgress'),
    (3, 4, '2026-12-15T10:35:00', '2026-12-15T10:45:00',
     N'Kiểm tra mã pin.', N'Đã đặt pin mới.', 'WaitingParts'),
    (4, 5, '2026-12-16T09:00:00', '2026-12-16T09:45:00',
     N'Vệ sinh cổng sạc, loa và thân máy.', N'Sạc và loa hoạt động tốt.', 'QualityCheck');

INSERT INTO dbo.PartUsage (ServiceOrderId, PartId, TechnicianId, Quantity, UnitPrice, UsedAt)
VALUES (1, 1, 1, 1, 350000, '2026-12-18T10:30:00');

-- 7. Thanh toán, bàn giao và bảo hành

CREATE TABLE dbo.Payments (
    PaymentId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.ServiceOrders(ServiceOrderId),
    TransactionCode VARCHAR(40) NOT NULL UNIQUE,
    Amount DECIMAL(18,2) NOT NULL CHECK (Amount > 0),
    PaymentMethod NVARCHAR(50) NOT NULL,
    PaidAt DATETIME2(0) NOT NULL,
    ReceivedBy INT NOT NULL REFERENCES dbo.Users(UserId),
    Notes NVARCHAR(250)
);

CREATE TABLE dbo.Handovers (
    HandoverId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL UNIQUE REFERENCES dbo.ServiceOrders(ServiceOrderId),
    HandedOverBy INT NOT NULL REFERENCES dbo.Users(UserId),
    HandedOverAt DATETIME2(0) NOT NULL,
    RecipientName NVARCHAR(150) NOT NULL,
    RecipientPhone VARCHAR(20) NOT NULL,
    DeviceState NVARCHAR(300) NOT NULL,
    ReturnedAccessories NVARCHAR(300),
    CustomerConfirmed BIT NOT NULL
);

CREATE TABLE dbo.Warranties (
    WarrantyId INT IDENTITY(1,1) PRIMARY KEY,
    ServiceOrderId INT NOT NULL REFERENCES dbo.Handovers(ServiceOrderId),
    Coverage NVARCHAR(300) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NOT NULL,
    CHECK (EndDate >= StartDate)
);

-- SC001 thanh toán một lần, SC005 thanh toán hai lần.
INSERT INTO dbo.Payments
    (ServiceOrderId, TransactionCode, Amount, PaymentMethod, PaidAt, ReceivedBy, Notes)
VALUES
    (1, 'GD001', 500000, N'Chuyển khoản', '2026-12-18T14:15:00', 1, N'Thanh toán đủ'),
    (5, 'GD002', 100000, N'Tiền mặt',     '2026-12-16T08:38:00', 4, N'Đặt cọc'),
    (5, 'GD003', 100000, N'Chuyển khoản', '2026-12-16T10:15:00', 4, N'Thanh toán phần còn lại');

INSERT INTO dbo.Handovers
    (ServiceOrderId, HandedOverBy, HandedOverAt, RecipientName, RecipientPhone,
     DeviceState, ReturnedAccessories, CustomerConfirmed)
VALUES
    (1, 1, '2026-12-18T14:20:00', N'Nguyễn Văn An', '0900000001',
     N'Máy lên nguồn bình thường và nhận sạc ổn định.', N'01 bộ sạc Dell 65 W', 1),
    (5, 1, '2026-12-16T10:30:00', N'Lý Bảo Nam', '0900000006',
     N'Đã vệ sinh và kiểm tra loa, cổng sạc.', N'01 ốp lưng', 1);

INSERT INTO dbo.Warranties (ServiceOrderId, Coverage, StartDate, EndDate)
VALUES (1, N'Jack nguồn Dell Inspiron 15 đã thay', '20261218', '20270318');

-- 8. Bảo trì định kỳ

CREATE TABLE dbo.MaintenancePlans (
    PlanId INT IDENTITY(1,1) PRIMARY KEY,
    DeviceId INT NOT NULL REFERENCES dbo.CustomerDevices(DeviceId),
    PlanName NVARCHAR(150) NOT NULL,
    StartDate DATE NOT NULL,
    IntervalMonths INT NOT NULL CHECK (IntervalMonths > 0),
    IsActive BIT NOT NULL DEFAULT 1
);

CREATE TABLE dbo.MaintenanceVisits (
    VisitId INT IDENTITY(1,1) PRIMARY KEY,
    PlanId INT NOT NULL REFERENCES dbo.MaintenancePlans(PlanId),
    ServiceOrderId INT REFERENCES dbo.ServiceOrders(ServiceOrderId),
    TechnicianId INT REFERENCES dbo.Technicians(TechnicianId),
    ScheduledDate DATE NOT NULL,
    ConfirmedAt DATETIME2(0),
    CompletedAt DATETIME2(0),
    CHECK (CompletedAt >= ConfirmedAt)
);

CREATE TABLE dbo.MaintenanceChecklistItems (
    ChecklistItemId INT IDENTITY(1,1) PRIMARY KEY,
    VisitId INT NOT NULL REFERENCES dbo.MaintenanceVisits(VisitId),
    ItemName NVARCHAR(150) NOT NULL,
    IsCompleted BIT NOT NULL DEFAULT 0,
    Result NVARCHAR(250)
);

INSERT INTO dbo.MaintenancePlans (DeviceId, PlanName, StartDate, IntervalMonths)
VALUES (6, N'Bảo trì Galaxy S23 mỗi 6 tháng', '20261216', 6);

INSERT INTO dbo.MaintenanceVisits
    (PlanId, ServiceOrderId, TechnicianId, ScheduledDate, ConfirmedAt, CompletedAt)
VALUES
    (1, 5, 2, '20261216', '2026-12-15T15:00:00', '2026-12-16T10:00:00'),
    (1, NULL, NULL, '20270616', NULL, NULL);

INSERT INTO dbo.MaintenanceChecklistItems (VisitId, ItemName, IsCompleted, Result)
VALUES
    (1, N'Vệ sinh cổng sạc', 1, N'Nhận sạc ổn định'),
    (1, N'Kiểm tra loa', 1, N'Âm thanh rõ'),
    (2, N'Vệ sinh cổng sạc', 0, NULL),
    (2, N'Kiểm tra loa', 0, NULL);
```

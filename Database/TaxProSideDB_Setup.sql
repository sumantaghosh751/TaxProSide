-- ============================================================
--   TaxProSide Database Script
--   Database: TaxProSideDB
--   All tables use prefix: TBL_MST_
--   All stored procedures use prefix: SP_MST_
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'TaxProSideDB')
BEGIN
    CREATE DATABASE TaxProSideDB;
END
GO

USE TaxProSideDB;
GO

-- ============================================================
-- TABLE: TBL_MST_VisitorLog
-- ============================================================
IF OBJECT_ID('TBL_MST_VisitorLog', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_VisitorLog (
        VisitorID       INT IDENTITY(1,1) PRIMARY KEY,
        IPAddress       NVARCHAR(50)    NULL,
        PCName          NVARCHAR(200)   NULL,
        Location        NVARCHAR(300)   NULL,
        City            NVARCHAR(100)   NULL,
        Country         NVARCHAR(100)   NULL,
        Browser         NVARCHAR(100)   NULL,
        OS              NVARCHAR(100)   NULL,
        PageVisited     NVARCHAR(500)   NULL,
        ISP             NVARCHAR(200)   NULL,
        VisitDateTime   DATETIME        NOT NULL DEFAULT GETDATE(),
        IsActive        BIT             NOT NULL DEFAULT 1
    );
    PRINT 'TBL_MST_VisitorLog created.';
END
GO

-- ============================================================
-- TABLE: TBL_MST_FreeQuote
-- ============================================================
IF OBJECT_ID('TBL_MST_FreeQuote', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_FreeQuote (
        QuoteID         INT IDENTITY(1,1) PRIMARY KEY,
        FullName        NVARCHAR(100)   NOT NULL,
        Email           NVARCHAR(150)   NOT NULL,
        Phone           NVARCHAR(20)    NOT NULL,
        CompanyName     NVARCHAR(200)   NOT NULL,
        ServiceType     NVARCHAR(100)   NOT NULL,
        TurnoverRange   NVARCHAR(100)   NULL,
        [Message]       NVARCHAR(MAX)   NULL,
        IsContacted     BIT             NOT NULL DEFAULT 0,
        CreatedOn       DATETIME        NOT NULL DEFAULT GETDATE(),
        ContactedOn     DATETIME        NULL,
        Notes           NVARCHAR(MAX)   NULL,
        IsActive        BIT             NOT NULL DEFAULT 1
    );
    PRINT 'TBL_MST_FreeQuote created.';
END
GO

-- ============================================================
-- TABLE: TBL_MST_Service
-- ============================================================
IF OBJECT_ID('TBL_MST_Service', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_Service (
        ServiceID       INT IDENTITY(1,1) PRIMARY KEY,
        ServiceName     NVARCHAR(150)   NOT NULL,
        [Description]   NVARCHAR(MAX)   NULL,
        IconClass       NVARCHAR(100)   NULL,
        ColorClass      NVARCHAR(50)    NULL,
        DisplayOrder    INT             NOT NULL DEFAULT 0,
        IsActive        BIT             NOT NULL DEFAULT 1,
        CreatedOn       DATETIME        NOT NULL DEFAULT GETDATE()
    );
    PRINT 'TBL_MST_Service created.';

    -- Seed services
    INSERT INTO TBL_MST_Service (ServiceName, [Description], IconClass, ColorClass, DisplayOrder) VALUES
    ('TDS Filing', 'Accurate and timely TDS return filing for all deductors. We handle Form 24Q (Salary), 26Q (Non-Salary), 27Q (Foreign Payments), and 27EQ with full compliance assurance.', 'fas fa-file-invoice', 'color-blue', 1),
    ('TCS Compliance', 'Complete TCS collection and return filing services. We cover all TCS provisions under Section 206C including sale of goods, liquor, timber, minerals, and high-value transactions.', 'fas fa-shield-alt', 'color-green', 2),
    ('TAN Registration', 'Quick TAN registration for businesses required to deduct TDS. Our team handles the entire online application with minimal documentation.', 'fas fa-id-card', 'color-orange', 3),
    ('Lower Deduction Certificate', 'Assistance in obtaining Form 13 for lower/nil TDS deduction from the Income Tax Department, saving significant cash flow.', 'fas fa-percent', 'color-purple', 4),
    ('TDS Refund Processing', 'Expert assistance in claiming excess TDS deducted through proper ITR filing, rectification, and follow-up with the tax department.', 'fas fa-undo-alt', 'color-red', 5),
    ('TDS Audit & Advisory', 'Comprehensive TDS audit to identify mismatches, short deductions, late deposits, and compliance gaps.', 'fas fa-search-dollar', 'color-teal', 6),
    ('26AS Reconciliation', 'Detailed reconciliation of Form 26AS with books of accounts to identify discrepancies and avoid demand notices.', 'fas fa-balance-scale', 'color-indigo', 7),
    ('TDS on Property', 'Specialized service for TDS on property purchase (Section 194-IA). We handle Form 26QB filing and issuance of Form 16B.', 'fas fa-home', 'color-brown', 8);
END
GO

-- ============================================================
-- TABLE: TBL_MST_Product
-- ============================================================
IF OBJECT_ID('TBL_MST_Product', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_Product (
        ProductID       INT IDENTITY(1,1) PRIMARY KEY,
        ProductName     NVARCHAR(200)   NOT NULL,
        [Description]   NVARCHAR(MAX)   NULL,
        ShortDescription NVARCHAR(500)  NULL,
        Price           DECIMAL(18,2)   NOT NULL,
        DiscountPrice   DECIMAL(18,2)   NULL,
        Category        NVARCHAR(100)   NULL,
        ImageUrl        NVARCHAR(500)   NULL,
        Features        NVARCHAR(MAX)   NULL,  -- pipe-separated
        ValidityPeriod  NVARCHAR(50)    NULL,
        MaxUsers        INT             NULL,
        IsFeatured      BIT             NOT NULL DEFAULT 0,
        IsActive        BIT             NOT NULL DEFAULT 1,
        CreatedOn       DATETIME        NOT NULL DEFAULT GETDATE()
    );
    PRINT 'TBL_MST_Product created.';

    -- Seed products
    INSERT INTO TBL_MST_Product (ProductName, ShortDescription, Price, DiscountPrice, Category, Features, ValidityPeriod, MaxUsers, IsFeatured) VALUES
    ('TDS Basic Plan', 'Perfect for startups & small firms', 2999, 1999, 'TDS Software', 'TDS Return Filing (24Q/26Q)|Form 16/16A Generation|Challan 281 Management|TRACES Integration|Email Support|2 Users', '1 Year', 2, 1),
    ('TDS Professional Plan', 'Ideal for growing businesses', 7999, 5999, 'TDS Software', 'All Basic Features|TCS Filing (27EQ)|Multi-Branch Support|Priority Phone Support|Audit Trail|10 Users|Custom Reports', '1 Year', 10, 1),
    ('TDS Enterprise Suite', 'Comprehensive compliance suite', 19999, 14999, 'TDS Software', 'All Pro Features|Dedicated Account Manager|REST API Access|Custom Integration|24x7 Support|Unlimited Users|White-label Option', '1 Year', NULL, 1),
    ('TDS Consultancy Package', 'Expert advisory + filing', 4999, 3499, 'Consultancy', 'Quarterly TDS Filing|Expert Review|Notice Handling|Compliance Calendar|Chat Support', 'Quarterly', NULL, 0);
END
GO

-- ============================================================
-- TABLE: TBL_MST_Order
-- ============================================================
IF OBJECT_ID('TBL_MST_Order', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_Order (
        OrderID         INT IDENTITY(1,1) PRIMARY KEY,
        OrderNumber     NVARCHAR(50)    NOT NULL UNIQUE,
        ProductID       INT             NOT NULL,
        ProductName     NVARCHAR(200)   NOT NULL,
        CustomerName    NVARCHAR(150)   NOT NULL,
        CustomerEmail   NVARCHAR(200)   NOT NULL,
        CustomerPhone   NVARCHAR(20)    NOT NULL,
        CompanyName     NVARCHAR(200)   NULL,
        GSTIN           NVARCHAR(20)    NULL,
        BillingAddress  NVARCHAR(500)   NULL,
        Amount          DECIMAL(18,2)   NOT NULL,
        TaxAmount       DECIMAL(18,2)   NOT NULL DEFAULT 0,
        TotalAmount     DECIMAL(18,2)   NOT NULL,
        PaymentStatus   NVARCHAR(50)    NOT NULL DEFAULT 'Pending',
        PaymentID       NVARCHAR(200)   NULL,
        PaymentMethod   NVARCHAR(100)   NULL,
        OrderDate       DATETIME        NOT NULL DEFAULT GETDATE(),
        PaymentDate     DATETIME        NULL,
        OrderStatus     NVARCHAR(50)    NOT NULL DEFAULT 'New',
        IsActive        BIT             NOT NULL DEFAULT 1,
        FOREIGN KEY (ProductID) REFERENCES TBL_MST_Product(ProductID)
    );
    PRINT 'TBL_MST_Order created.';
END
GO

-- ============================================================
-- TABLE: TBL_MST_Payment
-- ============================================================
IF OBJECT_ID('TBL_MST_Payment', 'U') IS NULL
BEGIN
    CREATE TABLE TBL_MST_Payment (
        PaymentID           INT IDENTITY(1,1) PRIMARY KEY,
        OrderID             INT             NOT NULL,
        PaymentReference    NVARCHAR(100)   NOT NULL,
        GatewayOrderID      NVARCHAR(200)   NOT NULL,
        GatewayPaymentID    NVARCHAR(200)   NULL,
        GatewaySignature    NVARCHAR(500)   NULL,
        Amount              DECIMAL(18,2)   NOT NULL,
        Currency            NVARCHAR(10)    NOT NULL DEFAULT 'INR',
        [Status]            NVARCHAR(50)    NOT NULL DEFAULT 'Initiated',
        InitiatedOn         DATETIME        NOT NULL DEFAULT GETDATE(),
        CompletedOn         DATETIME        NULL,
        FailureReason       NVARCHAR(500)   NULL,
        IsActive            BIT             NOT NULL DEFAULT 1,
        FOREIGN KEY (OrderID) REFERENCES TBL_MST_Order(OrderID)
    );
    PRINT 'TBL_MST_Payment created.';
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_SaveVisitorLog
-- ============================================================
IF OBJECT_ID('SP_MST_SaveVisitorLog', 'P') IS NOT NULL DROP PROCEDURE SP_MST_SaveVisitorLog;
GO
CREATE PROCEDURE SP_MST_SaveVisitorLog
    @IPAddress      NVARCHAR(50),
    @PCName         NVARCHAR(200),
    @Location       NVARCHAR(300),
    @City           NVARCHAR(100),
    @Country        NVARCHAR(100),
    @Browser        NVARCHAR(100),
    @OS             NVARCHAR(100),
    @PageVisited    NVARCHAR(500),
    @ISP            NVARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO TBL_MST_VisitorLog
        (IPAddress, PCName, Location, City, Country, Browser, OS, PageVisited, ISP, VisitDateTime)
    VALUES
        (@IPAddress, @PCName, @Location, @City, @Country, @Browser, @OS, @PageVisited, @ISP, GETDATE());
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_SaveFreeQuote
-- ============================================================
IF OBJECT_ID('SP_MST_SaveFreeQuote', 'P') IS NOT NULL DROP PROCEDURE SP_MST_SaveFreeQuote;
GO
CREATE PROCEDURE SP_MST_SaveFreeQuote
    @FullName       NVARCHAR(100),
    @Email          NVARCHAR(150),
    @Phone          NVARCHAR(20),
    @CompanyName    NVARCHAR(200),
    @ServiceType    NVARCHAR(100),
    @Message        NVARCHAR(MAX) = NULL,
    @TurnoverRange  NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    -- Prevent duplicate submission within 5 minutes from same email
    IF NOT EXISTS (
        SELECT 1 FROM TBL_MST_FreeQuote
        WHERE Email = @Email AND CreatedOn >= DATEADD(MINUTE, -5, GETDATE())
    )
    BEGIN
        INSERT INTO TBL_MST_FreeQuote
            (FullName, Email, Phone, CompanyName, ServiceType, [Message], TurnoverRange, CreatedOn)
        VALUES
            (@FullName, @Email, @Phone, @CompanyName, @ServiceType, @Message, @TurnoverRange, GETDATE());
    END
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_GetAllServices
-- ============================================================
IF OBJECT_ID('SP_MST_GetAllServices', 'P') IS NOT NULL DROP PROCEDURE SP_MST_GetAllServices;
GO
CREATE PROCEDURE SP_MST_GetAllServices
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ServiceID, ServiceName, [Description], IconClass, ColorClass, DisplayOrder, IsActive
    FROM TBL_MST_Service
    WHERE IsActive = 1
    ORDER BY DisplayOrder;
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_GetAllProducts
-- ============================================================
IF OBJECT_ID('SP_MST_GetAllProducts', 'P') IS NOT NULL DROP PROCEDURE SP_MST_GetAllProducts;
GO
CREATE PROCEDURE SP_MST_GetAllProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProductID, ProductName, [Description], ShortDescription, Price, DiscountPrice,
           Category, ImageUrl, Features, ValidityPeriod, MaxUsers, IsFeatured, IsActive, CreatedOn
    FROM TBL_MST_Product
    WHERE IsActive = 1
    ORDER BY Price ASC;
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_GetFeaturedProducts
-- ============================================================
IF OBJECT_ID('SP_MST_GetFeaturedProducts', 'P') IS NOT NULL DROP PROCEDURE SP_MST_GetFeaturedProducts;
GO
CREATE PROCEDURE SP_MST_GetFeaturedProducts
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 3 ProductID, ProductName, [Description], ShortDescription, Price, DiscountPrice,
           Category, ImageUrl, Features, ValidityPeriod, MaxUsers, IsFeatured, IsActive, CreatedOn
    FROM TBL_MST_Product
    WHERE IsActive = 1 AND IsFeatured = 1
    ORDER BY Price ASC;
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_GetProductByID
-- ============================================================
IF OBJECT_ID('SP_MST_GetProductByID', 'P') IS NOT NULL DROP PROCEDURE SP_MST_GetProductByID;
GO
CREATE PROCEDURE SP_MST_GetProductByID
    @ProductID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProductID, ProductName, [Description], ShortDescription, Price, DiscountPrice,
           Category, ImageUrl, Features, ValidityPeriod, MaxUsers, IsFeatured, IsActive, CreatedOn
    FROM TBL_MST_Product
    WHERE ProductID = @ProductID AND IsActive = 1;
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_CreateOrder
-- ============================================================
IF OBJECT_ID('SP_MST_CreateOrder', 'P') IS NOT NULL DROP PROCEDURE SP_MST_CreateOrder;
GO
CREATE PROCEDURE SP_MST_CreateOrder
    @OrderNumber    NVARCHAR(50),
    @ProductID      INT,
    @ProductName    NVARCHAR(200),
    @CustomerName   NVARCHAR(150),
    @CustomerEmail  NVARCHAR(200),
    @CustomerPhone  NVARCHAR(20),
    @CompanyName    NVARCHAR(200) = NULL,
    @GSTIN          NVARCHAR(20)  = NULL,
    @BillingAddress NVARCHAR(500) = NULL,
    @Amount         DECIMAL(18,2),
    @TaxAmount      DECIMAL(18,2),
    @TotalAmount    DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO TBL_MST_Order
        (OrderNumber, ProductID, ProductName, CustomerName, CustomerEmail, CustomerPhone,
         CompanyName, GSTIN, BillingAddress, Amount, TaxAmount, TotalAmount, OrderDate)
    VALUES
        (@OrderNumber, @ProductID, @ProductName, @CustomerName, @CustomerEmail, @CustomerPhone,
         @CompanyName, @GSTIN, @BillingAddress, @Amount, @TaxAmount, @TotalAmount, GETDATE());
    SELECT SCOPE_IDENTITY() AS NewOrderID;
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_InitiatePayment
-- ============================================================
IF OBJECT_ID('SP_MST_InitiatePayment', 'P') IS NOT NULL DROP PROCEDURE SP_MST_InitiatePayment;
GO
CREATE PROCEDURE SP_MST_InitiatePayment
    @OrderID            INT,
    @PaymentReference   NVARCHAR(100),
    @GatewayOrderID     NVARCHAR(200),
    @Amount             DECIMAL(18,2),
    @Currency           NVARCHAR(10) = 'INR'
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO TBL_MST_Payment
        (OrderID, PaymentReference, GatewayOrderID, Amount, Currency, [Status], InitiatedOn)
    VALUES
        (@OrderID, @PaymentReference, @GatewayOrderID, @Amount, @Currency, 'Initiated', GETDATE());
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_UpdatePaymentSuccess
-- ============================================================
IF OBJECT_ID('SP_MST_UpdatePaymentSuccess', 'P') IS NOT NULL DROP PROCEDURE SP_MST_UpdatePaymentSuccess;
GO
CREATE PROCEDURE SP_MST_UpdatePaymentSuccess
    @OrderNumber        NVARCHAR(50),
    @GatewayPaymentID   NVARCHAR(200),
    @GatewayOrderID     NVARCHAR(200),
    @GatewaySignature   NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        -- Update Order
        UPDATE TBL_MST_Order
        SET PaymentStatus = 'Paid',
            PaymentID     = @GatewayPaymentID,
            PaymentMethod = 'Razorpay',
            PaymentDate   = GETDATE(),
            OrderStatus   = 'Confirmed'
        WHERE OrderNumber = @OrderNumber;

        -- Update Payment record
        UPDATE TBL_MST_Payment
        SET GatewayPaymentID  = @GatewayPaymentID,
            GatewaySignature  = @GatewaySignature,
            [Status]          = 'Success',
            CompletedOn       = GETDATE()
        WHERE GatewayOrderID = @GatewayOrderID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- ============================================================
-- STORED PROCEDURE: SP_MST_GetAllQuotes  (Admin use)
-- ============================================================
IF OBJECT_ID('SP_MST_GetAllQuotes', 'P') IS NOT NULL DROP PROCEDURE SP_MST_GetAllQuotes;
GO
CREATE PROCEDURE SP_MST_GetAllQuotes
AS
BEGIN
    SET NOCOUNT ON;
    SELECT QuoteID, FullName, Email, Phone, CompanyName, ServiceType, TurnoverRange,
           [Message], IsContacted, CreatedOn
    FROM TBL_MST_FreeQuote
    WHERE IsActive = 1
    ORDER BY CreatedOn DESC;
END
GO

PRINT '============================================================';
PRINT 'TaxProSideDB setup complete!';
PRINT 'Tables created: TBL_MST_VisitorLog, TBL_MST_FreeQuote,';
PRINT '                TBL_MST_Service, TBL_MST_Product,';
PRINT '                TBL_MST_Order, TBL_MST_Payment';
PRINT 'SPs created:    SP_MST_SaveVisitorLog, SP_MST_SaveFreeQuote,';
PRINT '                SP_MST_GetAllServices, SP_MST_GetAllProducts,';
PRINT '                SP_MST_GetFeaturedProducts, SP_MST_GetProductByID,';
PRINT '                SP_MST_CreateOrder, SP_MST_InitiatePayment,';
PRINT '                SP_MST_UpdatePaymentSuccess, SP_MST_GetAllQuotes';
PRINT '============================================================';
GO

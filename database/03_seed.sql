USE MLG_Assessment;
GO

SET XACT_ABORT ON;
BEGIN TRANSACTION;

INSERT INTO dbo.Stores (BranchName, Address)
SELECT v.BranchName, v.Address
FROM (VALUES
    (N'Sucursal Centro', N'Zona Centro, Los Mochis, Sinaloa'),
    (N'Sucursal Norte', N'Zona Norte, Los Mochis, Sinaloa'),
    (N'Sucursal Sur', N'Zona Sur, Los Mochis, Sinaloa'),
    (N'Sucursal Oriente', N'Zona Oriente, Los Mochis, Sinaloa')
) AS v(BranchName, Address)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Stores s
    WHERE s.BranchName = v.BranchName
);

INSERT INTO dbo.Products (Code, Description, Price, ImageUrl, Stock)
SELECT v.Code, v.Description, v.Price, v.ImageUrl, v.Stock
FROM (VALUES
    (N'ART-001', N'Teclado inalámbrico', 450.00, N'/uploads/products/11111111111111111111111111111111.jpg', 20),
    (N'ART-002', N'Mouse inalámbrico', 250.00, N'/uploads/products/22222222222222222222222222222222.jpg', 10),
    (N'ART-003', N'Monitor LED de 24 pulgadas', 2800.00, N'/uploads/products/33333333333333333333333333333333.jpg', 0)
) AS v(Code, Description, Price, ImageUrl, Stock)
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.Products p
    WHERE p.Code = v.Code
);

INSERT INTO dbo.ProductStores (ProductId, StoreId)
SELECT p.Id, s.Id
FROM (VALUES
    (N'ART-001', N'Sucursal Centro'),
    (N'ART-001', N'Sucursal Norte'),
    (N'ART-002', N'Sucursal Centro'),
    (N'ART-002', N'Sucursal Sur'),
    (N'ART-003', N'Sucursal Norte'),
    (N'ART-003', N'Sucursal Oriente')
) AS v(Code, BranchName)
INNER JOIN dbo.Products p ON p.Code = v.Code
INNER JOIN dbo.Stores s ON s.BranchName = v.BranchName
WHERE NOT EXISTS (
    SELECT 1 FROM dbo.ProductStores ps
    WHERE ps.ProductId = p.Id AND ps.StoreId = s.Id
);

COMMIT TRANSACTION;
GO
-- Sqlite
DELETE FROM "Product" WHERE "Id" = @p0
--   @p0 = Int64 5
DELETE FROM "Product" WHERE "UnitPrice" < @p0
--   @p0 = Double 10
DELETE FROM "Product"

-- MySql
DELETE FROM `Product` WHERE `Id` = @p0
--   @p0 = Int64 5
DELETE FROM `Product` WHERE `UnitPrice` < @p0
--   @p0 = Decimal 10
DELETE FROM `Product`

-- PostgreSql
DELETE FROM "product" WHERE "id" = @p0
--   @p0 = Int64 5
DELETE FROM "product" WHERE "unit_price" < @p0
--   @p0 = Decimal 10
DELETE FROM "product"

-- SqlServer
DELETE FROM [Product] WHERE [Id] = @p0
--   @p0 = Int64 5
DELETE FROM [Product] WHERE [UnitPrice] < @p0
--   @p0 = Decimal 10
DELETE FROM [Product]


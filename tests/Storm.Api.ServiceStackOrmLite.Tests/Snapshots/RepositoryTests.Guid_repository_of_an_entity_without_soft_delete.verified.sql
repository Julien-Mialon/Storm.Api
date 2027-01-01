-- Sqlite
-- ExistsById
SELECT 'exists' 
FROM "OrderLine"
WHERE ("Id" = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
-- GetById
SELECT "Id", "OrderId", "ProductId", "Quantity", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "OrderLine"
WHERE ("Id" = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
-- List
SELECT "Id", "OrderId", "ProductId", "Quantity", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "OrderLine"
-- Create
INSERT INTO "OrderLine" ("Id","OrderId","ProductId","Quantity","EntityCreatedDate","EntityUpdatedDate") VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @OrderId = 7 (Int64, DbType.Int64)
--   @ProductId = 8 (Int64, DbType.Int64)
--   @Quantity = 2 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "OrderLine" ("Id","OrderId","ProductId","Quantity","EntityCreatedDate","EntityUpdatedDate") VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @OrderId = 7 (Int64, DbType.Int64)
--   @ProductId = 8 (Int64, DbType.Int64)
--   @Quantity = 2 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "OrderLine" SET "OrderId"=@OrderId, "ProductId"=@ProductId, "Quantity"=@Quantity, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @OrderId = 7 (Int64, DbType.Int64)
--   @ProductId = 8 (Int64, DbType.Int64)
--   @Quantity = 2 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "OrderLine" SET "OrderId"=@OrderId, "ProductId"=@ProductId, "Quantity"=@Quantity, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @OrderId = 7 (Int64, DbType.Int64)
--   @ProductId = 8 (Int64, DbType.Int64)
--   @Quantity = 2 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "OrderLine" WHERE "Id" = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
-- Delete entity
DELETE FROM "OrderLine" WHERE "Id"=@Id AND "OrderId"=@OrderId AND "ProductId"=@ProductId AND "Quantity"=@Quantity AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @OrderId = 7 (Int64, DbType.Int64)
--   @ProductId = 8 (Int64, DbType.Int64)
--   @Quantity = 2 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)

-- MySql
-- ExistsById
SELECT 'exists' 
FROM `OrderLine`
WHERE (`Id` = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
-- GetById
SELECT `Id`, `OrderId`, `ProductId`, `Quantity`, `EntityCreatedDate`, `EntityUpdatedDate` 
FROM `OrderLine`
WHERE (`Id` = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
-- List
SELECT `Id`, `OrderId`, `ProductId`, `Quantity`, `EntityCreatedDate`, `EntityUpdatedDate` 
FROM `OrderLine`
-- Create
INSERT INTO `OrderLine` (`Id`,`OrderId`,`ProductId`,`Quantity`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @OrderId = 7 (Int64, MySqlDbType.Int64)
--   @ProductId = 8 (Int64, MySqlDbType.Int64)
--   @Quantity = 2 (Int32, MySqlDbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO `OrderLine` (`Id`,`OrderId`,`ProductId`,`Quantity`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @OrderId = 7 (Int64, MySqlDbType.Int64)
--   @ProductId = 8 (Int64, MySqlDbType.Int64)
--   @Quantity = 2 (Int32, MySqlDbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE `OrderLine` SET `OrderId`=@OrderId, `ProductId`=@ProductId, `Quantity`=@Quantity, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @OrderId = 7 (Int64, MySqlDbType.Int64)
--   @ProductId = 8 (Int64, MySqlDbType.Int64)
--   @Quantity = 2 (Int32, MySqlDbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE `OrderLine` SET `OrderId`=@OrderId, `ProductId`=@ProductId, `Quantity`=@Quantity, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @OrderId = 7 (Int64, MySqlDbType.Int64)
--   @ProductId = 8 (Int64, MySqlDbType.Int64)
--   @Quantity = 2 (Int32, MySqlDbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM `OrderLine` WHERE `Id` = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
-- Delete entity
DELETE FROM `OrderLine` WHERE `Id`=@Id AND `OrderId`=@OrderId AND `ProductId`=@ProductId AND `Quantity`=@Quantity AND `EntityCreatedDate`=@EntityCreatedDate AND `EntityUpdatedDate` IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @OrderId = 7 (Int64, MySqlDbType.Int64)
--   @ProductId = 8 (Int64, MySqlDbType.Int64)
--   @Quantity = 2 (Int32, MySqlDbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)

-- PostgreSql
-- ExistsById
SELECT 'exists' 
FROM "order_line"
WHERE ("id" = :0)
LIMIT 1
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
-- GetById
SELECT "id", "order_id", "product_id", "quantity", "entity_created_date", "entity_updated_date" 
FROM "order_line"
WHERE ("id" = :0)
LIMIT 1
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
-- List
SELECT "id", "order_id", "product_id", "quantity", "entity_created_date", "entity_updated_date" 
FROM "order_line"
-- Create
INSERT INTO "order_line" ("id","order_id","product_id","quantity","entity_created_date","entity_updated_date") VALUES (:Id,:OrderId,:ProductId,:Quantity,:EntityCreatedDate,:EntityUpdatedDate)
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :OrderId = 7 (Int64, NpgsqlDbType.Bigint)
--   :ProductId = 8 (Int64, NpgsqlDbType.Bigint)
--   :Quantity = 2 (Int32, NpgsqlDbType.Integer)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "order_line" ("id","order_id","product_id","quantity","entity_created_date","entity_updated_date") VALUES (:Id,:OrderId,:ProductId,:Quantity,:EntityCreatedDate,:EntityUpdatedDate)
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :OrderId = 7 (Int64, NpgsqlDbType.Bigint)
--   :ProductId = 8 (Int64, NpgsqlDbType.Bigint)
--   :Quantity = 2 (Int32, NpgsqlDbType.Integer)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Update
UPDATE "order_line" SET "order_id"=:OrderId, "product_id"=:ProductId, "quantity"=:Quantity, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :OrderId = 7 (Int64, NpgsqlDbType.Bigint)
--   :ProductId = 8 (Int64, NpgsqlDbType.Bigint)
--   :Quantity = 2 (Int32, NpgsqlDbType.Integer)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- Update several
-- TRANSACTION BEGIN
UPDATE "order_line" SET "order_id"=:OrderId, "product_id"=:ProductId, "quantity"=:Quantity, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :OrderId = 7 (Int64, NpgsqlDbType.Bigint)
--   :ProductId = 8 (Int64, NpgsqlDbType.Bigint)
--   :Quantity = 2 (Int32, NpgsqlDbType.Integer)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "order_line" WHERE "id" = :0
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
-- Delete entity
DELETE FROM "order_line" WHERE "id"=:Id AND "order_id"=:OrderId AND "product_id"=:ProductId AND "quantity"=:Quantity AND "entity_created_date"=:EntityCreatedDate AND "entity_updated_date" IS NULL
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :OrderId = 7 (Int64, NpgsqlDbType.Bigint)
--   :ProductId = 8 (Int64, NpgsqlDbType.Bigint)
--   :Quantity = 2 (Int32, NpgsqlDbType.Integer)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
-- ExistsById
SELECT TOP 1 'exists' 
FROM "OrderLine"
WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- GetById
SELECT TOP 1 "Id", "OrderId", "ProductId", "Quantity", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "OrderLine"
WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- List
SELECT "Id", "OrderId", "ProductId", "Quantity", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "OrderLine"
-- Create
INSERT INTO "OrderLine" ("Id","OrderId","ProductId","Quantity","EntityCreatedDate","EntityUpdatedDate") VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @OrderId = 7 (Int64, SqlDbType.BigInt)
--   @ProductId = 8 (Int64, SqlDbType.BigInt)
--   @Quantity = 2 (Int32, SqlDbType.Int)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "OrderLine" ("Id","OrderId","ProductId","Quantity","EntityCreatedDate","EntityUpdatedDate") VALUES (@Id,@OrderId,@ProductId,@Quantity,@EntityCreatedDate,@EntityUpdatedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @OrderId = 7 (Int64, SqlDbType.BigInt)
--   @ProductId = 8 (Int64, SqlDbType.BigInt)
--   @Quantity = 2 (Int32, SqlDbType.Int)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "OrderLine" SET "OrderId"=@OrderId, "ProductId"=@ProductId, "Quantity"=@Quantity, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @OrderId = 7 (Int64, SqlDbType.BigInt)
--   @ProductId = 8 (Int64, SqlDbType.BigInt)
--   @Quantity = 2 (Int32, SqlDbType.Int)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "OrderLine" SET "OrderId"=@OrderId, "ProductId"=@ProductId, "Quantity"=@Quantity, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @OrderId = 7 (Int64, SqlDbType.BigInt)
--   @ProductId = 8 (Int64, SqlDbType.BigInt)
--   @Quantity = 2 (Int32, SqlDbType.Int)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "OrderLine" WHERE "Id" = @0
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- Delete entity
DELETE FROM "OrderLine" WHERE "Id"=@Id AND "OrderId"=@OrderId AND "ProductId"=@ProductId AND "Quantity"=@Quantity AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @OrderId = 7 (Int64, SqlDbType.BigInt)
--   @ProductId = 8 (Int64, SqlDbType.BigInt)
--   @Quantity = 2 (Int32, SqlDbType.Int)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)

-- Sqlite
-- ExistsById
SELECT 'exists' 
FROM "Order"
WHERE ("Id" = @0)
LIMIT 1
--   @0 = 7 (Int64, DbType.Int64)
-- GetById
SELECT "Id", "CollationId", "CreatorId", "ApproverId", "Total", "Comment", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "Order"
WHERE ("Id" = @0)
LIMIT 1
--   @0 = 7 (Int64, DbType.Int64)
-- List
SELECT "Id", "CollationId", "CreatorId", "ApproverId", "Total", "Comment", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "Order"
-- Create
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT last_insert_rowid()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @ApproverId = NULL (DBNull, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @Comment = NULL (DBNull, DbType.String, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "Order" WHERE "Id" = @0
--   @0 = 7 (Int64, DbType.Int64)
-- Delete entity
DELETE FROM "Order" WHERE "Id"=@Id AND "CollationId"=@CollationId AND "CreatorId"=@CreatorId AND "ApproverId" IS NULL AND "Total"=@Total AND "Comment" IS NULL AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Total = 12.5 (Decimal, DbType.Decimal)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
-- ExistsById
SELECT 'exists' 
FROM `Order`
WHERE (`Id` = @0)
LIMIT 1
--   @0 = 7 (Int64, MySqlDbType.Int64)
-- GetById
SELECT `Id`, `CollationId`, `CreatorId`, `ApproverId`, `Total`, `Comment`, `EntityCreatedDate`, `EntityUpdatedDate` 
FROM `Order`
WHERE (`Id` = @0)
LIMIT 1
--   @0 = 7 (Int64, MySqlDbType.Int64)
-- List
SELECT `Id`, `CollationId`, `CreatorId`, `ApproverId`, `Total`, `Comment`, `EntityCreatedDate`, `EntityUpdatedDate` 
FROM `Order`
-- Create
INSERT INTO `Order` (`CollationId`,`CreatorId`,`ApproverId`,`Total`,`Comment`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT LAST_INSERT_ID()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO `Order` (`CollationId`,`CreatorId`,`ApproverId`,`Total`,`Comment`,`EntityCreatedDate`,`EntityUpdatedDate`) VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE `Order` SET `CollationId`=@CollationId, `CreatorId`=@CreatorId, `ApproverId`=@ApproverId, `Total`=@Total, `Comment`=@Comment, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE `Order` SET `CollationId`=@CollationId, `CreatorId`=@CreatorId, `ApproverId`=@ApproverId, `Total`=@Total, `Comment`=@Comment, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @ApproverId = NULL (DBNull, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @Comment = NULL (DBNull, MySqlDbType.VarChar, size 255)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM `Order` WHERE `Id` = @0
--   @0 = 7 (Int64, MySqlDbType.Int64)
-- Delete entity
DELETE FROM `Order` WHERE `Id`=@Id AND `CollationId`=@CollationId AND `CreatorId`=@CreatorId AND `ApproverId` IS NULL AND `Total`=@Total AND `Comment` IS NULL AND `EntityCreatedDate`=@EntityCreatedDate AND `EntityUpdatedDate` IS NULL
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Total = 12.5 (Decimal, MySqlDbType.Decimal)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
-- ExistsById
SELECT 'exists' 
FROM "order"
WHERE ("id" = :0)
LIMIT 1
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
-- GetById
SELECT "id", "collation_id", "creator_id", "approver_id", "total", "comment", "entity_created_date", "entity_updated_date" 
FROM "order"
WHERE ("id" = :0)
LIMIT 1
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
-- List
SELECT "id", "collation_id", "creator_id", "approver_id", "total", "comment", "entity_created_date", "entity_updated_date" 
FROM "order"
-- Create
INSERT INTO "order" ("collation_id","creator_id","approver_id","total","comment","entity_created_date","entity_updated_date") VALUES (:CollationId,:CreatorId,:ApproverId,:Total,:Comment,:EntityCreatedDate,:EntityUpdatedDate) RETURNING "id"
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "order" ("collation_id","creator_id","approver_id","total","comment","entity_created_date","entity_updated_date") VALUES (:CollationId,:CreatorId,:ApproverId,:Total,:Comment,:EntityCreatedDate,:EntityUpdatedDate)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Update
UPDATE "order" SET "collation_id"=:CollationId, "creator_id"=:CreatorId, "approver_id"=:ApproverId, "total"=:Total, "comment"=:Comment, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- Update several
-- TRANSACTION BEGIN
UPDATE "order" SET "collation_id"=:CollationId, "creator_id"=:CreatorId, "approver_id"=:ApproverId, "total"=:Total, "comment"=:Comment, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :ApproverId = NULL (DBNull, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :Comment = NULL (DBNull, NpgsqlDbType.Text, size 4000)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "order" WHERE "id" = :0
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
-- Delete entity
DELETE FROM "order" WHERE "id"=:Id AND "collation_id"=:CollationId AND "creator_id"=:CreatorId AND "approver_id" IS NULL AND "total"=:Total AND "comment" IS NULL AND "entity_created_date"=:EntityCreatedDate AND "entity_updated_date" IS NULL
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Total = 12.5 (Decimal, NpgsqlDbType.Numeric)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
-- ExistsById
SELECT TOP 1 'exists' 
FROM "Order"
WHERE ("Id" = @0)
--   @0 = 7 (Int64, SqlDbType.BigInt)
-- GetById
SELECT TOP 1 "Id", "CollationId", "CreatorId", "ApproverId", "Total", "Comment", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "Order"
WHERE ("Id" = @0)
--   @0 = 7 (Int64, SqlDbType.BigInt)
-- List
SELECT "Id", "CollationId", "CreatorId", "ApproverId", "Total", "Comment", "EntityCreatedDate", "EntityUpdatedDate" 
FROM "Order"
-- Create
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate); SELECT SCOPE_IDENTITY()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Order" ("CollationId","CreatorId","ApproverId","Total","Comment","EntityCreatedDate","EntityUpdatedDate") VALUES (@CollationId,@CreatorId,@ApproverId,@Total,@Comment,@EntityCreatedDate,@EntityUpdatedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Order" SET "CollationId"=@CollationId, "CreatorId"=@CreatorId, "ApproverId"=@ApproverId, "Total"=@Total, "Comment"=@Comment, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @ApproverId = NULL (DBNull, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @Comment = NULL (DBNull, SqlDbType.NVarChar, size 4000)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
DELETE FROM "Order" WHERE "Id" = @0
--   @0 = 7 (Int64, SqlDbType.BigInt)
-- Delete entity
DELETE FROM "Order" WHERE "Id"=@Id AND "CollationId"=@CollationId AND "CreatorId"=@CreatorId AND "ApproverId" IS NULL AND "Total"=@Total AND "Comment" IS NULL AND "EntityCreatedDate"=@EntityCreatedDate AND "EntityUpdatedDate" IS NULL
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @CreatorId = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Total = 12.5 (Decimal, SqlDbType.Decimal, precision 3.1)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)

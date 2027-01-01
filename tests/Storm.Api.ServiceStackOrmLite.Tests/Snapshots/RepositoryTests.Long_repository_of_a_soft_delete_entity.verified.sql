-- Sqlite
-- ExistsById
SELECT 'exists' 
FROM "Product"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
LIMIT 1
--   @0 = 7 (Int64, DbType.Int64)
--   @1 = 0 (Int32, DbType.Int32)
-- GetById
SELECT "Id", "CollationId", "Name", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Product"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
LIMIT 1
--   @0 = 7 (Int64, DbType.Int64)
--   @1 = 0 (Int32, DbType.Int32)
-- List
SELECT "Id", "CollationId", "Name", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Product"
WHERE ("IsDeleted" = @0)
--   @0 = 0 (Int32, DbType.Int32)
-- Create
INSERT INTO "Product" ("CollationId","Name","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate); SELECT last_insert_rowid()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @Name = 'Book' (String, DbType.String, size 4000)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Product" ("CollationId","Name","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @Name = 'Book' (String, DbType.String, size 4000)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @Name = 'Book' (String, DbType.String, size 4000)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @Name = 'Book' (String, DbType.String, size 4000)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "Product" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 7 (Int64, DbType.Int64)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- Delete entity
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, DbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, DbType.Guid)
--   @Name = 'Book' (String, DbType.String, size 4000)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
-- ExistsById
SELECT 'exists' 
FROM `Product`
WHERE (`Id` = @0) AND (`IsDeleted` = @1)
LIMIT 1
--   @0 = 7 (Int64, MySqlDbType.Int64)
--   @1 = False (Boolean, MySqlDbType.UByte)
-- GetById
SELECT `Id`, `CollationId`, `Name`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Product`
WHERE (`Id` = @0) AND (`IsDeleted` = @1)
LIMIT 1
--   @0 = 7 (Int64, MySqlDbType.Int64)
--   @1 = False (Boolean, MySqlDbType.UByte)
-- List
SELECT `Id`, `CollationId`, `Name`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Product`
WHERE (`IsDeleted` = @0)
--   @0 = False (Boolean, MySqlDbType.UByte)
-- Create
INSERT INTO `Product` (`CollationId`,`Name`,`IsDeleted`,`EntityCreatedDate`,`EntityUpdatedDate`,`EntityDeletedDate`) VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate); SELECT LAST_INSERT_ID()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @Name = 'Book' (String, MySqlDbType.VarChar, size 4)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO `Product` (`CollationId`,`Name`,`IsDeleted`,`EntityCreatedDate`,`EntityUpdatedDate`,`EntityDeletedDate`) VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @Name = 'Book' (String, MySqlDbType.VarChar, size 4)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE `Product` SET `CollationId`=@CollationId, `Name`=@Name, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @Name = 'Book' (String, MySqlDbType.VarChar, size 4)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE `Product` SET `CollationId`=@CollationId, `Name`=@Name, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @Name = 'Book' (String, MySqlDbType.VarChar, size 4)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE `Product` SET `IsDeleted`=@IsDeleted, `EntityDeletedDate`=@EntityDeletedDate WHERE (`Id` = @0)
--   @0 = 7 (Int64, MySqlDbType.Int64)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- Delete entity
UPDATE `Product` SET `CollationId`=@CollationId, `Name`=@Name, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 7 (Int64, MySqlDbType.Int64)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, MySqlDbType.Guid)
--   @Name = 'Book' (String, MySqlDbType.VarChar, size 4)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
-- ExistsById
SELECT 'exists' 
FROM "product"
WHERE ("id" = :0) AND ("is_deleted" = :1)
LIMIT 1
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
--   :1 = False (Boolean, NpgsqlDbType.Boolean)
-- GetById
SELECT "id", "collation_id", "name", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "product"
WHERE ("id" = :0) AND ("is_deleted" = :1)
LIMIT 1
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
--   :1 = False (Boolean, NpgsqlDbType.Boolean)
-- List
SELECT "id", "collation_id", "name", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "product"
WHERE ("is_deleted" = :0)
--   :0 = False (Boolean, NpgsqlDbType.Boolean)
-- Create
INSERT INTO "product" ("collation_id","name","is_deleted","entity_created_date","entity_updated_date","entity_deleted_date") VALUES (:CollationId,:Name,:IsDeleted,:EntityCreatedDate,:EntityUpdatedDate,:EntityDeletedDate) RETURNING "id"
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :Name = 'Book' (String, NpgsqlDbType.Text, size 4000)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "product" ("collation_id","name","is_deleted","entity_created_date","entity_updated_date","entity_deleted_date") VALUES (:CollationId,:Name,:IsDeleted,:EntityCreatedDate,:EntityUpdatedDate,:EntityDeletedDate)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :Name = 'Book' (String, NpgsqlDbType.Text, size 4000)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Update
UPDATE "product" SET "collation_id"=:CollationId, "name"=:Name, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :Name = 'Book' (String, NpgsqlDbType.Text, size 4000)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Update several
-- TRANSACTION BEGIN
UPDATE "product" SET "collation_id"=:CollationId, "name"=:Name, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :Name = 'Book' (String, NpgsqlDbType.Text, size 4000)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "product" SET "is_deleted"=:IsDeleted, "entity_deleted_date"=:EntityDeletedDate WHERE ("id" = :0)
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- Delete entity
UPDATE "product" SET "collation_id"=:CollationId, "name"=:Name, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 7 (Int64, NpgsqlDbType.Bigint)
--   :CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, NpgsqlDbType.Uuid)
--   :Name = 'Book' (String, NpgsqlDbType.Text, size 4000)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
-- ExistsById
SELECT TOP 1 'exists' 
FROM "Product"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
--   @0 = 7 (Int64, SqlDbType.BigInt)
--   @1 = False (Boolean, SqlDbType.Bit)
-- GetById
SELECT TOP 1 "Id", "CollationId", "Name", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Product"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
--   @0 = 7 (Int64, SqlDbType.BigInt)
--   @1 = False (Boolean, SqlDbType.Bit)
-- List
SELECT "Id", "CollationId", "Name", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Product"
WHERE ("IsDeleted" = @0)
--   @0 = False (Boolean, SqlDbType.Bit)
-- Create
INSERT INTO "Product" ("CollationId","Name","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate); SELECT SCOPE_IDENTITY()
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @Name = 'Book' (String, SqlDbType.NVarChar, size 4000)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Product" ("CollationId","Name","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@CollationId,@Name,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @Name = 'Book' (String, SqlDbType.NVarChar, size 4000)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @Name = 'Book' (String, SqlDbType.NVarChar, size 4000)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @Name = 'Book' (String, SqlDbType.NVarChar, size 4000)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "Product" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 7 (Int64, SqlDbType.BigInt)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- Delete entity
UPDATE "Product" SET "CollationId"=@CollationId, "Name"=@Name, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 7 (Int64, SqlDbType.BigInt)
--   @CollationId = 01234567-89ab-cdef-0123-456789abcdef (Guid, SqlDbType.UniqueIdentifier)
--   @Name = 'Book' (String, SqlDbType.NVarChar, size 4000)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 0001-01-01T00:00:00.0000000 Unspecified (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)

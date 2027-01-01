-- Sqlite
-- ExistsById
SELECT 'exists' 
FROM "Users"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @1 = 0 (Int32, DbType.Int32)
-- GetById
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @1 = 0 (Int32, DbType.Int32)
-- List
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("IsDeleted" = @0)
--   @0 = 0 (Int32, DbType.Int32)
-- Create
INSERT INTO "Users" ("Id","Email","DisplayName","LoginCount","IsAdmin","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Users" ("Id","Email","DisplayName","LoginCount","IsAdmin","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 0 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, DbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "Users" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- Delete entity
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @Email = 'user@example.com' (String, DbType.String, size 4000)
--   @DisplayName = 'User' (String, DbType.String, size 4000)
--   @LoginCount = 3 (Int32, DbType.Int32)
--   @IsAdmin = 1 (Int32, DbType.Int32)
--   @IsDeleted = 1 (Int32, DbType.Int32)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, DbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)

-- MySql
-- ExistsById
SELECT 'exists' 
FROM `Users`
WHERE (`Id` = @0) AND (`IsDeleted` = @1)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @1 = False (Boolean, MySqlDbType.UByte)
-- GetById
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
WHERE (`Id` = @0) AND (`IsDeleted` = @1)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @1 = False (Boolean, MySqlDbType.UByte)
-- List
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
WHERE (`IsDeleted` = @0)
--   @0 = False (Boolean, MySqlDbType.UByte)
-- Create
INSERT INTO `Users` (`Id`,`Email`,`DisplayName`,`LoginCount`,`IsAdmin`,`IsDeleted`,`EntityCreatedDate`,`EntityUpdatedDate`,`EntityDeletedDate`) VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO `Users` (`Id`,`Email`,`DisplayName`,`LoginCount`,`IsAdmin`,`IsDeleted`,`EntityCreatedDate`,`EntityUpdatedDate`,`EntityDeletedDate`) VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE `Users` SET `Email`=@Email, `DisplayName`=@DisplayName, `LoginCount`=@LoginCount, `IsAdmin`=@IsAdmin, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE `Users` SET `Email`=@Email, `DisplayName`=@DisplayName, `LoginCount`=@LoginCount, `IsAdmin`=@IsAdmin, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = False (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, MySqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE `Users` SET `IsDeleted`=@IsDeleted, `EntityDeletedDate`=@EntityDeletedDate WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- Delete entity
UPDATE `Users` SET `Email`=@Email, `DisplayName`=@DisplayName, `LoginCount`=@LoginCount, `IsAdmin`=@IsAdmin, `IsDeleted`=@IsDeleted, `EntityCreatedDate`=@EntityCreatedDate, `EntityUpdatedDate`=@EntityUpdatedDate, `EntityDeletedDate`=@EntityDeletedDate WHERE `Id`=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @Email = 'user@example.com' (String, MySqlDbType.VarChar, size 16)
--   @DisplayName = 'User' (String, MySqlDbType.VarChar, size 4)
--   @LoginCount = 3 (Int32, MySqlDbType.Int32)
--   @IsAdmin = True (Boolean, MySqlDbType.UByte)
--   @IsDeleted = True (Boolean, MySqlDbType.UByte)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, MySqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)

-- PostgreSql
-- ExistsById
SELECT 'exists' 
FROM "Users"
WHERE ("id" = :0) AND ("is_deleted" = :1)
LIMIT 1
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :1 = False (Boolean, NpgsqlDbType.Boolean)
-- GetById
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
WHERE ("id" = :0) AND ("is_deleted" = :1)
LIMIT 1
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :1 = False (Boolean, NpgsqlDbType.Boolean)
-- List
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
WHERE ("is_deleted" = :0)
--   :0 = False (Boolean, NpgsqlDbType.Boolean)
-- Create
INSERT INTO "Users" ("id","email","display_name","login_count","is_admin","is_deleted","entity_created_date","entity_updated_date","entity_deleted_date") VALUES (:Id,:Email,:DisplayName,:LoginCount,:IsAdmin,:IsDeleted,:EntityCreatedDate,:EntityUpdatedDate,:EntityDeletedDate)
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Users" ("id","email","display_name","login_count","is_admin","is_deleted","entity_created_date","entity_updated_date","entity_deleted_date") VALUES (:Id,:Email,:DisplayName,:LoginCount,:IsAdmin,:IsDeleted,:EntityCreatedDate,:EntityUpdatedDate,:EntityDeletedDate)
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Update
UPDATE "Users" SET "email"=:Email, "display_name"=:DisplayName, "login_count"=:LoginCount, "is_admin"=:IsAdmin, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Users" SET "email"=:Email, "display_name"=:DisplayName, "login_count"=:LoginCount, "is_admin"=:IsAdmin, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = False (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "Users" SET "is_deleted"=:IsDeleted, "entity_deleted_date"=:EntityDeletedDate WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- Delete entity
UPDATE "Users" SET "email"=:Email, "display_name"=:DisplayName, "login_count"=:LoginCount, "is_admin"=:IsAdmin, "is_deleted"=:IsDeleted, "entity_created_date"=:EntityCreatedDate, "entity_updated_date"=:EntityUpdatedDate, "entity_deleted_date"=:EntityDeletedDate WHERE "id"=:Id
--   :Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :Email = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)
--   :DisplayName = 'User' (String, NpgsqlDbType.Text, size 4000)
--   :LoginCount = 3 (Int32, NpgsqlDbType.Integer)
--   :IsAdmin = True (Boolean, NpgsqlDbType.Boolean)
--   :IsDeleted = True (Boolean, NpgsqlDbType.Boolean)
--   :EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
--   :EntityUpdatedDate = NULL (DBNull, NpgsqlDbType.Timestamp)
--   :EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
-- ExistsById
SELECT TOP 1 'exists' 
FROM "Users"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @1 = False (Boolean, SqlDbType.Bit)
-- GetById
SELECT TOP 1 "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("Id" = @0) AND ("IsDeleted" = @1)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @1 = False (Boolean, SqlDbType.Bit)
-- List
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("IsDeleted" = @0)
--   @0 = False (Boolean, SqlDbType.Bit)
-- Create
INSERT INTO "Users" ("Id","Email","DisplayName","LoginCount","IsAdmin","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- Create several
-- TRANSACTION BEGIN
INSERT INTO "Users" ("Id","Email","DisplayName","LoginCount","IsAdmin","IsDeleted","EntityCreatedDate","EntityUpdatedDate","EntityDeletedDate") VALUES (@Id,@Email,@DisplayName,@LoginCount,@IsAdmin,@IsDeleted,@EntityCreatedDate,@EntityUpdatedDate,@EntityDeletedDate)
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Update
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- Update several
-- TRANSACTION BEGIN
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = False (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityDeletedDate = NULL (DBNull, SqlDbType.DateTime)
-- TRANSACTION COMMIT
-- Delete by id
UPDATE "Users" SET "IsDeleted"=@IsDeleted, "EntityDeletedDate"=@EntityDeletedDate WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- Delete entity
UPDATE "Users" SET "Email"=@Email, "DisplayName"=@DisplayName, "LoginCount"=@LoginCount, "IsAdmin"=@IsAdmin, "IsDeleted"=@IsDeleted, "EntityCreatedDate"=@EntityCreatedDate, "EntityUpdatedDate"=@EntityUpdatedDate, "EntityDeletedDate"=@EntityDeletedDate WHERE "Id"=@Id
--   @Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @Email = 'user@example.com' (String, SqlDbType.NVarChar, size 4000)
--   @DisplayName = 'User' (String, SqlDbType.NVarChar, size 4000)
--   @LoginCount = 3 (Int32, SqlDbType.Int)
--   @IsAdmin = True (Boolean, SqlDbType.Bit)
--   @IsDeleted = True (Boolean, SqlDbType.Bit)
--   @EntityCreatedDate = 2026-02-02T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
--   @EntityUpdatedDate = NULL (DBNull, SqlDbType.DateTime)
--   @EntityDeletedDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)

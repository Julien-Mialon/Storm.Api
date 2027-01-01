-- Sqlite
-- with a condition
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("Id" = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
-- ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
LIMIT 1
-- by id
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" FROM "Users" WHERE "Id" = @Id
--   Id = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)

-- MySql
-- with a condition
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
WHERE (`Id` = @0)
LIMIT 1
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
-- ordered
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email`
LIMIT 1
-- by id
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` FROM `Users` WHERE `Id` = @Id
--   Id = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)

-- PostgreSql
-- with a condition
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
WHERE ("id" = :0)
LIMIT 1
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
-- ordered
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email"
LIMIT 1
-- by id
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" FROM "Users" WHERE "id" = :Id
--   Id = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)

-- SqlServer
-- with a condition
SELECT TOP 1 "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- ordered
SELECT TOP 1 "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
-- by id
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" FROM "Users" WHERE "Id" = @Id
--   Id = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)

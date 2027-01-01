-- Sqlite
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("IsDeleted" = @0)
--   @0 = 0 (Int32, DbType.Int32)

-- MySql
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
WHERE (`IsDeleted` = @0)
--   @0 = False (Boolean, MySqlDbType.UByte)

-- PostgreSql
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
WHERE ("is_deleted" = :0)
--   :0 = False (Boolean, NpgsqlDbType.Boolean)

-- SqlServer
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
WHERE ("IsDeleted" = @0)
--   @0 = False (Boolean, SqlDbType.Bit)

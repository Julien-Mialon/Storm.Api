-- Sqlite
-- OrderBy, ThenByDescending
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email", "LoginCount" DESC
-- OrderByDescending, ThenBy
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email" DESC, "LoginCount"

-- MySql
-- OrderBy, ThenByDescending
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email`, `LoginCount` DESC
-- OrderByDescending, ThenBy
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email` DESC, `LoginCount`

-- PostgreSql
-- OrderBy, ThenByDescending
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email", "login_count" DESC
-- OrderByDescending, ThenBy
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email" DESC, "login_count"

-- SqlServer
-- OrderBy, ThenByDescending
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email", "LoginCount" DESC
-- OrderByDescending, ThenBy
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email" DESC, "LoginCount"

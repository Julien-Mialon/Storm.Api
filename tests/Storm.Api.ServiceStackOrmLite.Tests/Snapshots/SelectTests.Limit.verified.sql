-- Sqlite
-- rows, ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
LIMIT 10
-- rows, not ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
LIMIT 10
-- skip and rows, ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
LIMIT 10 OFFSET 20
-- skip and rows, not ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
LIMIT 10 OFFSET 20
-- skip only
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
LIMIT 2147483647 OFFSET 20

-- MySql
-- rows, ordered
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email`
LIMIT 10
-- rows, not ordered
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
LIMIT 10
-- skip and rows, ordered
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email`
LIMIT 10 OFFSET 20
-- skip and rows, not ordered
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
LIMIT 10 OFFSET 20
-- skip only
SELECT `Id`, `Email`, `DisplayName`, `LoginCount`, `IsAdmin`, `IsDeleted`, `EntityCreatedDate`, `EntityUpdatedDate`, `EntityDeletedDate` 
FROM `Users`
ORDER BY `Email`
LIMIT 2147483647 OFFSET 20

-- PostgreSql
-- rows, ordered
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email"
LIMIT 10
-- rows, not ordered
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
LIMIT 10
-- skip and rows, ordered
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email"
LIMIT 10 OFFSET 20
-- skip and rows, not ordered
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
LIMIT 10 OFFSET 20
-- skip only
SELECT "id", "email", "display_name", "login_count", "is_admin", "is_deleted", "entity_created_date", "entity_updated_date", "entity_deleted_date" 
FROM "Users"
ORDER BY "email"
LIMIT 2147483647 OFFSET 20

-- SqlServer
-- rows, ordered
SELECT TOP 10 "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email"
-- rows, not ordered
SELECT TOP 10 "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
-- skip and rows, ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email" OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY
-- skip and rows, not ordered
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users" ORDER BY "Users"."Id" OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY
-- skip only
SELECT "Id", "Email", "DisplayName", "LoginCount", "IsAdmin", "IsDeleted", "EntityCreatedDate", "EntityUpdatedDate", "EntityDeletedDate" 
FROM "Users"
ORDER BY "Email" OFFSET 20 ROWS

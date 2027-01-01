-- Sqlite
-- column
SELECT "Email" 
FROM "Users"
-- distinct column
SELECT DISTINCT "Email" 
FROM "Users"
-- scalar
SELECT "LoginCount" 
FROM "Users"
WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
-- maximum
SELECT Max("LoginCount") 
FROM "Users"

-- MySql
-- column
SELECT `Email` 
FROM `Users`
-- distinct column
SELECT DISTINCT `Email` 
FROM `Users`
-- scalar
SELECT `LoginCount` 
FROM `Users`
WHERE (`Id` = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
-- maximum
SELECT Max(`LoginCount`) 
FROM `Users`

-- PostgreSql
-- column
SELECT "email" 
FROM "Users"
-- distinct column
SELECT DISTINCT "email" 
FROM "Users"
-- scalar
SELECT "login_count" 
FROM "Users"
WHERE ("id" = :0)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
-- maximum
SELECT Max("login_count") 
FROM "Users"

-- SqlServer
-- column
SELECT "Email" 
FROM "Users"
-- distinct column
SELECT DISTINCT "Email" 
FROM "Users"
-- scalar
SELECT "LoginCount" 
FROM "Users"
WHERE ("Id" = @0)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- maximum
SELECT Max("LoginCount") 
FROM "Users"

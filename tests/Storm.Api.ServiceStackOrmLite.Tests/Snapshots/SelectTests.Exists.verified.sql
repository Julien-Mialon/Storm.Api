-- Sqlite
SELECT 'exists' 
FROM "Users"
WHERE ("Email" = @0)
LIMIT 1
--   @0 = 'user@example.com' (String, DbType.String, size 4000)

-- MySql
SELECT 'exists' 
FROM `Users`
WHERE (`Email` = @0)
LIMIT 1
--   @0 = 'user@example.com' (String, MySqlDbType.VarChar, size 16)

-- PostgreSql
SELECT 'exists' 
FROM "Users"
WHERE ("email" = :0)
LIMIT 1
--   :0 = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
SELECT TOP 1 'exists' 
FROM "Users"
WHERE ("Email" = @0)
--   @0 = 'user@example.com' (String, SqlDbType.NVarChar)

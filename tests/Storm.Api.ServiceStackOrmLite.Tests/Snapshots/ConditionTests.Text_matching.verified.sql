-- Sqlite
-- x => x.Text == "It's"
SELECT "Id" 
FROM "EveryType"
WHERE ("Text" = @0)
--   @0 = 'It's' (String, DbType.String, size 4000)
-- x => x.Text.StartsWith("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = 'Abc%' (String, DbType.String, size 4000)
-- x => x.Text.EndsWith("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%Abc' (String, DbType.String, size 4000)
-- x => x.Text.Contains("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%Abc%' (String, DbType.String, size 4000)
-- x => !x.Text.Contains("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE NOT ("Text" like @0)
--   @0 = '%Abc%' (String, DbType.String, size 4000)
-- x => x.Text.StartsWith("")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%' (String, DbType.String, size 4000)

-- MySql
-- x => x.Text == "It's"
SELECT `Id` 
FROM `EveryType`
WHERE (`Text` = @0)
--   @0 = 'It's' (String, MySqlDbType.VarChar, size 4)
-- x => x.Text.StartsWith("Abc")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0
--   @0 = 'Abc%' (String, MySqlDbType.VarChar, size 4)
-- x => x.Text.EndsWith("Abc")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0
--   @0 = '%Abc' (String, MySqlDbType.VarChar, size 4)
-- x => x.Text.Contains("Abc")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0
--   @0 = '%Abc%' (String, MySqlDbType.VarChar, size 5)
-- x => !x.Text.Contains("Abc")
SELECT `Id` 
FROM `EveryType`
WHERE NOT (`Text` like @0)
--   @0 = '%Abc%' (String, MySqlDbType.VarChar, size 5)
-- x => x.Text.StartsWith("")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0
--   @0 = '%' (String, MySqlDbType.VarChar, size 1)

-- PostgreSql
-- x => x.Text == "It's"
SELECT "id" 
FROM "every_type"
WHERE ("text" = :0)
--   :0 = 'It's' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.StartsWith("Abc")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0
--   :0 = 'Abc%' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.EndsWith("Abc")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0
--   :0 = '%Abc' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.Contains("Abc")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0
--   :0 = '%Abc%' (String, NpgsqlDbType.Text, size 4000)
-- x => !x.Text.Contains("Abc")
SELECT "id" 
FROM "every_type"
WHERE NOT ("text" like :0)
--   :0 = '%Abc%' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.StartsWith("")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0
--   :0 = '%' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- x => x.Text == "It's"
SELECT "Id" 
FROM "EveryType"
WHERE ("Text" = @0)
--   @0 = 'It's' (String, SqlDbType.NVarChar)
-- x => x.Text.StartsWith("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = 'Abc%' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.EndsWith("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%Abc' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.Contains("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%Abc%' (String, SqlDbType.NVarChar, size 4000)
-- x => !x.Text.Contains("Abc")
SELECT "Id" 
FROM "EveryType"
WHERE NOT ("Text" like @0)
--   @0 = '%Abc%' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.StartsWith("")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0
--   @0 = '%' (String, SqlDbType.NVarChar, size 4000)

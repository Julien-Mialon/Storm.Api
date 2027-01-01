-- Sqlite
-- x => x.Text.StartsWith("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '50^%^_a%' (String, DbType.String, size 4000)
-- x => x.Text.EndsWith("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%50^%^_a' (String, DbType.String, size 4000)
-- x => x.Text.Contains("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%50^%^_a%' (String, DbType.String, size 4000)
-- x => x.Text.Contains(@"a\b^c[d]'e")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%a^\b^^c[d]'e%' (String, DbType.String, size 4000)

-- MySql
-- x => x.Text.StartsWith("50%_a")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0 escape '^'
--   @0 = '50^%^_a%' (String, MySqlDbType.VarChar, size 8)
-- x => x.Text.EndsWith("50%_a")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0 escape '^'
--   @0 = '%50^%^_a' (String, MySqlDbType.VarChar, size 8)
-- x => x.Text.Contains("50%_a")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0 escape '^'
--   @0 = '%50^%^_a%' (String, MySqlDbType.VarChar, size 9)
-- x => x.Text.Contains(@"a\b^c[d]'e")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` like @0 escape '^'
--   @0 = '%a^\b^^c[d]'e%' (String, MySqlDbType.VarChar, size 14)

-- PostgreSql
-- x => x.Text.StartsWith("50%_a")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0 escape '^'
--   :0 = '50^%^_a%' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.EndsWith("50%_a")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0 escape '^'
--   :0 = '%50^%^_a' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.Contains("50%_a")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0 escape '^'
--   :0 = '%50^%^_a%' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.Contains(@"a\b^c[d]'e")
SELECT "id" 
FROM "every_type"
WHERE "text" like :0 escape '^'
--   :0 = '%a^\b^^c[d]'e%' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- x => x.Text.StartsWith("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '50^%^_a%' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.EndsWith("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%50^%^_a' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.Contains("50%_a")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%50^%^_a%' (String, SqlDbType.NVarChar, size 4000)
-- x => x.Text.Contains(@"a\b^c[d]'e")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" like @0 escape '^'
--   @0 = '%a^\b^^c[d]'e%' (String, SqlDbType.NVarChar, size 4000)

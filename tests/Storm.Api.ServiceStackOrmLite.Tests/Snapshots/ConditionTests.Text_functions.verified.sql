-- Sqlite
-- x => x.Text.ToLower() == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE (lower("Text") = @0)
--   @0 = 'abc' (String, DbType.String, size 4000)
-- x => x.Text.ToUpper() == "ABC"
SELECT "Id" 
FROM "EveryType"
WHERE (upper("Text") = @0)
--   @0 = 'ABC' (String, DbType.String, size 4000)
-- x => x.Text.Trim() == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE (ltrim(rtrim("Text")) = @0)
--   @0 = 'abc' (String, DbType.String, size 4000)
-- x => x.Text.Length > 3
SELECT "Id" 
FROM "EveryType"
WHERE (LENGTH("Text") > @0)
--   @0 = 3 (Int32, DbType.Int32)
-- x => x.Text + x.ShortText == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE ("Text" || "ShortText" = @0)
--   @0 = 'abc' (String, DbType.String, size 4000)

-- MySql
-- x => x.Text.ToLower() == "abc"
SELECT `Id` 
FROM `EveryType`
WHERE (lower(`Text`) = @0)
--   @0 = 'abc' (String, MySqlDbType.VarChar, size 3)
-- x => x.Text.ToUpper() == "ABC"
SELECT `Id` 
FROM `EveryType`
WHERE (upper(`Text`) = @0)
--   @0 = 'ABC' (String, MySqlDbType.VarChar, size 3)
-- x => x.Text.Trim() == "abc"
SELECT `Id` 
FROM `EveryType`
WHERE (ltrim(rtrim(`Text`)) = @0)
--   @0 = 'abc' (String, MySqlDbType.VarChar, size 3)
-- x => x.Text.Length > 3
SELECT `Id` 
FROM `EveryType`
WHERE (CHAR_LENGTH(`Text`) > @0)
--   @0 = 3 (Int32, MySqlDbType.Int32)
-- x => x.Text + x.ShortText == "abc"
SELECT `Id` 
FROM `EveryType`
WHERE (CONCAT(`Text`, `ShortText`) = @0)
--   @0 = 'abc' (String, MySqlDbType.VarChar, size 3)

-- PostgreSql
-- x => x.Text.ToLower() == "abc"
SELECT "id" 
FROM "every_type"
WHERE (lower("text") = :0)
--   :0 = 'abc' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.ToUpper() == "ABC"
SELECT "id" 
FROM "every_type"
WHERE (upper("text") = :0)
--   :0 = 'ABC' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.Trim() == "abc"
SELECT "id" 
FROM "every_type"
WHERE (ltrim(rtrim("text")) = :0)
--   :0 = 'abc' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Text.Length > 3
SELECT "id" 
FROM "every_type"
WHERE (CHAR_LENGTH("text") > :0)
--   :0 = 3 (Int32, NpgsqlDbType.Integer)
-- x => x.Text + x.ShortText == "abc"
SELECT "id" 
FROM "every_type"
WHERE ("text" || "short_text" = :0)
--   :0 = 'abc' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- x => x.Text.ToLower() == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE (lower("Text") = @0)
--   @0 = 'abc' (String, SqlDbType.NVarChar)
-- x => x.Text.ToUpper() == "ABC"
SELECT "Id" 
FROM "EveryType"
WHERE (upper("Text") = @0)
--   @0 = 'ABC' (String, SqlDbType.NVarChar)
-- x => x.Text.Trim() == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE (ltrim(rtrim("Text")) = @0)
--   @0 = 'abc' (String, SqlDbType.NVarChar)
-- x => x.Text.Length > 3
SELECT "Id" 
FROM "EveryType"
WHERE (LEN("Text") > @0)
--   @0 = 3 (Int32, SqlDbType.Int)
-- x => x.Text + x.ShortText == "abc"
SELECT "Id" 
FROM "EveryType"
WHERE (CONCAT("Text", "ShortText") = @0)
--   @0 = 'abc' (String, SqlDbType.NVarChar)

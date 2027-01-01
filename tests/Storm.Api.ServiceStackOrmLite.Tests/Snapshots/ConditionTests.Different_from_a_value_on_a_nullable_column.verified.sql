-- Sqlite
-- x => x.NullableInt != 5
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" <> @0)
--   @0 = 5 (Int32, DbType.Int32)
-- x => x.NullableText != "a"
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" <> @0)
--   @0 = 'a' (String, DbType.String, size 4000)
-- x => !(x.NullableInt == 5)
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("NullableInt" = @0))
--   @0 = 5 (Int32, DbType.Int32)
-- x => (x.NullableInt ?? 0) != 5
SELECT "Id" 
FROM "EveryType"
WHERE (COALESCE("NullableInt",@0) <> @1)
--   @0 = 0 (Int32, DbType.Int32)
--   @1 = 5 (Int32, DbType.Int32)

-- MySql
-- x => x.NullableInt != 5
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableInt` <> @0)
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => x.NullableText != "a"
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableText` <> @0)
--   @0 = 'a' (String, MySqlDbType.VarChar, size 1)
-- x => !(x.NullableInt == 5)
SELECT `Id` 
FROM `EveryType`
WHERE NOT ((`NullableInt` = @0))
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => (x.NullableInt ?? 0) != 5
SELECT `Id` 
FROM `EveryType`
WHERE (COALESCE(`NullableInt`,@0) <> @1)
--   @0 = 0 (Int32, MySqlDbType.Int32)
--   @1 = 5 (Int32, MySqlDbType.Int32)

-- PostgreSql
-- x => x.NullableInt != 5
SELECT "id" 
FROM "every_type"
WHERE ("nullable_int" <> :0)
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => x.NullableText != "a"
SELECT "id" 
FROM "every_type"
WHERE ("nullable_text" <> :0)
--   :0 = 'a' (String, NpgsqlDbType.Text, size 4000)
-- x => !(x.NullableInt == 5)
SELECT "id" 
FROM "every_type"
WHERE NOT (("nullable_int" = :0))
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => (x.NullableInt ?? 0) != 5
SELECT "id" 
FROM "every_type"
WHERE (COALESCE("nullable_int",:0) <> :1)
--   :0 = 0 (Int32, NpgsqlDbType.Integer)
--   :1 = 5 (Int32, NpgsqlDbType.Integer)

-- SqlServer
-- x => x.NullableInt != 5
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableInt" <> @0)
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => x.NullableText != "a"
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableText" <> @0)
--   @0 = 'a' (String, SqlDbType.NVarChar)
-- x => !(x.NullableInt == 5)
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("NullableInt" = @0))
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => (x.NullableInt ?? 0) != 5
SELECT "Id" 
FROM "EveryType"
WHERE (COALESCE("NullableInt",@0) <> @1)
--   @0 = 0 (Int32, SqlDbType.Int)
--   @1 = 5 (Int32, SqlDbType.Int)

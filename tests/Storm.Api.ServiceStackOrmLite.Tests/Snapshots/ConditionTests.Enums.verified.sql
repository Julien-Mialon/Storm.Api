-- Sqlite
-- x => x.Color == Color.Green
SELECT "Id" 
FROM "EveryType"
WHERE ("Color" = @0)
--   @0 = 'Green' (String, DbType.String, size 4000)
-- x => x.Color != color
SELECT "Id" 
FROM "EveryType"
WHERE ("Color" <> @0)
--   @0 = 'Blue' (String, DbType.String, size 4000)
-- x => x.NullableColor == color
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableColor" = @0)
--   @0 = 'Blue' (String, DbType.String, size 4000)
-- x => x.NullableColor == null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableColor" is null)
-- x => x.NumericColor == NumericColor.Green
SELECT "Id" 
FROM "EveryType"
WHERE ("NumericColor" = @0)
--   @0 = 1 (Int64, DbType.Int64)
-- x => x.Permissions == (Permissions.Read | Permissions.Write)
SELECT "Id" 
FROM "EveryType"
WHERE ("Permissions" = @0)
--   @0 = 3 (Int64, DbType.Int64)
-- x => (x.Permissions & Permissions.Write) == Permissions.Write
SELECT "Id" 
FROM "EveryType"
WHERE (("Permissions" & @0) = @1)
--   @0 = 2 (Int64, DbType.Int64)
--   @1 = 2 (Int32, DbType.Int32)

-- MySql
-- x => x.Color == Color.Green
SELECT `Id` 
FROM `EveryType`
WHERE (`Color` = @0)
--   @0 = 'Green' (String, MySqlDbType.VarChar, size 5)
-- x => x.Color != color
SELECT `Id` 
FROM `EveryType`
WHERE (`Color` <> @0)
--   @0 = 'Blue' (String, MySqlDbType.VarChar, size 4)
-- x => x.NullableColor == color
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableColor` = @0)
--   @0 = 'Blue' (String, MySqlDbType.VarChar, size 4)
-- x => x.NullableColor == null
SELECT `Id` 
FROM `EveryType`
WHERE (`NullableColor` is null)
-- x => x.NumericColor == NumericColor.Green
SELECT `Id` 
FROM `EveryType`
WHERE (`NumericColor` = @0)
--   @0 = 1 (Int64, MySqlDbType.Int64)
-- x => x.Permissions == (Permissions.Read | Permissions.Write)
SELECT `Id` 
FROM `EveryType`
WHERE (`Permissions` = @0)
--   @0 = 3 (Int64, MySqlDbType.Int64)
-- x => (x.Permissions & Permissions.Write) == Permissions.Write
SELECT `Id` 
FROM `EveryType`
WHERE ((`Permissions` & @0) = @1)
--   @0 = 2 (Int64, MySqlDbType.Int64)
--   @1 = 2 (Int32, MySqlDbType.Int32)

-- PostgreSql
-- x => x.Color == Color.Green
SELECT "id" 
FROM "every_type"
WHERE ("color" = :0)
--   :0 = 'Green' (String, NpgsqlDbType.Text, size 4000)
-- x => x.Color != color
SELECT "id" 
FROM "every_type"
WHERE ("color" <> :0)
--   :0 = 'Blue' (String, NpgsqlDbType.Text, size 4000)
-- x => x.NullableColor == color
SELECT "id" 
FROM "every_type"
WHERE ("nullable_color" = :0)
--   :0 = 'Blue' (String, NpgsqlDbType.Text, size 4000)
-- x => x.NullableColor == null
SELECT "id" 
FROM "every_type"
WHERE ("nullable_color" is null)
-- x => x.NumericColor == NumericColor.Green
SELECT "id" 
FROM "every_type"
WHERE ("numeric_color" = :0)
--   :0 = 1 (Int64, NpgsqlDbType.Bigint)
-- x => x.Permissions == (Permissions.Read | Permissions.Write)
SELECT "id" 
FROM "every_type"
WHERE ("permissions" = :0)
--   :0 = 3 (Int64, NpgsqlDbType.Bigint)
-- x => (x.Permissions & Permissions.Write) == Permissions.Write
SELECT "id" 
FROM "every_type"
WHERE (("permissions" & :0) = :1)
--   :0 = 2 (Int64, NpgsqlDbType.Bigint)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)

-- SqlServer
-- x => x.Color == Color.Green
SELECT "Id" 
FROM "EveryType"
WHERE ("Color" = @0)
--   @0 = 'Green' (String, SqlDbType.NVarChar)
-- x => x.Color != color
SELECT "Id" 
FROM "EveryType"
WHERE ("Color" <> @0)
--   @0 = 'Blue' (String, SqlDbType.NVarChar)
-- x => x.NullableColor == color
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableColor" = @0)
--   @0 = 'Blue' (String, SqlDbType.NVarChar)
-- x => x.NullableColor == null
SELECT "Id" 
FROM "EveryType"
WHERE ("NullableColor" is null)
-- x => x.NumericColor == NumericColor.Green
SELECT "Id" 
FROM "EveryType"
WHERE ("NumericColor" = @0)
--   @0 = 1 (Int64, SqlDbType.BigInt)
-- x => x.Permissions == (Permissions.Read | Permissions.Write)
SELECT "Id" 
FROM "EveryType"
WHERE ("Permissions" = @0)
--   @0 = 3 (Int64, SqlDbType.BigInt)
-- x => (x.Permissions & Permissions.Write) == Permissions.Write
SELECT "Id" 
FROM "EveryType"
WHERE (("Permissions" & @0) = @1)
--   @0 = 2 (Int64, SqlDbType.BigInt)
--   @1 = 2 (Int32, SqlDbType.Int)

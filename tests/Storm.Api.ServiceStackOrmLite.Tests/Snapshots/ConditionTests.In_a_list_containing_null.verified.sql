-- Sqlite
-- x => Sql.In(x.NullableInt, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE "NullableInt" IN (@0,@1)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = NULL (DBNull, DbType.String)

-- MySql
-- x => Sql.In(x.NullableInt, numbers)
SELECT `Id` 
FROM `EveryType`
WHERE `NullableInt` IN (@0,@1)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = NULL (DBNull, MySqlDbType.VarChar)

-- PostgreSql
-- x => Sql.In(x.NullableInt, numbers)
SELECT "id" 
FROM "every_type"
WHERE "nullable_int" IN (:0,:1)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = NULL (DBNull, NpgsqlDbType.Unknown)

-- SqlServer
-- x => Sql.In(x.NullableInt, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE "NullableInt" IN (@0,@1)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = NULL (DBNull, SqlDbType.NVarChar)

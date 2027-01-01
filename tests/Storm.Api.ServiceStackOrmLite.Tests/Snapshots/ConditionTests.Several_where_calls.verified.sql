-- Sqlite
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" = @0) OR ("Int" = @1)) AND ("Long" = @2)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 2 (Int32, DbType.Int32)
--   @2 = 3 (Int64, DbType.Int64)
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = @0) AND ("Long" = @1) OR ("Short" = @2)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 3 (Int64, DbType.Int64)
--   @2 = 4 (Int32, DbType.Int32)

-- MySql
SELECT `Id` 
FROM `EveryType`
WHERE ((`Int` = @0) OR (`Int` = @1)) AND (`Long` = @2)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 2 (Int32, MySqlDbType.Int32)
--   @2 = 3 (Int64, MySqlDbType.Int64)
SELECT `Id` 
FROM `EveryType`
WHERE (`Int` = @0) AND (`Long` = @1) OR (`Short` = @2)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 3 (Int64, MySqlDbType.Int64)
--   @2 = 4 (Int32, MySqlDbType.Int32)

-- PostgreSql
SELECT "id" 
FROM "every_type"
WHERE (("int" = :0) OR ("int" = :1)) AND ("long" = :2)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)
--   :2 = 3 (Int64, NpgsqlDbType.Bigint)
SELECT "id" 
FROM "every_type"
WHERE ("int" = :0) AND ("long" = :1) OR ("short" = :2)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 3 (Int64, NpgsqlDbType.Bigint)
--   :2 = 4 (Int32, NpgsqlDbType.Integer)

-- SqlServer
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" = @0) OR ("Int" = @1)) AND ("Long" = @2)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 2 (Int32, SqlDbType.Int)
--   @2 = 3 (Int64, SqlDbType.BigInt)
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = @0) AND ("Long" = @1) OR ("Short" = @2)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 3 (Int64, SqlDbType.BigInt)
--   @2 = 4 (Int32, SqlDbType.Int)

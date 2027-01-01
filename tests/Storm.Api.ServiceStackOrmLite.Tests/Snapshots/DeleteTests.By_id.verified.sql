-- Sqlite
-- one
DELETE FROM "Order" WHERE "Id" = @0
--   @0 = 7 (Int32, DbType.Int32)
-- several
DELETE FROM "Order" WHERE "Id" IN (@0,@1)
--   @0 = 7 (Int64, DbType.Int64, size 8000)
--   @1 = 8 (Int64, DbType.Int64, size 8000)

-- MySql
-- one
DELETE FROM `Order` WHERE `Id` = @0
--   @0 = 7 (Int32, MySqlDbType.Int32)
-- several
DELETE FROM `Order` WHERE `Id` IN (@0,@1)
--   @0 = 7 (Int64, MySqlDbType.Int64, size 255)
--   @1 = 8 (Int64, MySqlDbType.Int64, size 255)

-- PostgreSql
-- one
DELETE FROM "order" WHERE "id" = :0
--   :0 = 7 (Int32, NpgsqlDbType.Integer)
-- several
DELETE FROM "order" WHERE "id" IN (:0,:1)
--   :0 = 7 (Int64, NpgsqlDbType.Bigint)
--   :1 = 8 (Int64, NpgsqlDbType.Bigint)

-- SqlServer
-- one
DELETE FROM "Order" WHERE "Id" = @0
--   @0 = 7 (Int32, SqlDbType.Int)
-- several
DELETE FROM "Order" WHERE "Id" IN (@0,@1)
--   @0 = 7 (Int64, SqlDbType.BigInt, size 8000)
--   @1 = 8 (Int64, SqlDbType.BigInt, size 8000)

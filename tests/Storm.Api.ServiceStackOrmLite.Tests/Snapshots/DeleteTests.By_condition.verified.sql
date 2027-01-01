-- Sqlite
DELETE FROM "Order" WHERE ("Total" > @0)
--   @0 = 10 (Decimal, DbType.Decimal)

-- MySql
DELETE FROM `Order` WHERE (`Total` > @0)
--   @0 = 10 (Decimal, MySqlDbType.Decimal)

-- PostgreSql
DELETE FROM "order" WHERE ("total" > :0)
--   :0 = 10 (Decimal, NpgsqlDbType.Numeric)

-- SqlServer
DELETE FROM "Order" WHERE ("Total" > @0)
--   @0 = 10 (Decimal, SqlDbType.Decimal, precision 2.0)

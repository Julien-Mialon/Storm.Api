-- Sqlite
-- x => x.Int == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = @0)
--   @0 = 5 (Int32, DbType.Int32)
-- x => x.Int != 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" <> @0)
--   @0 = 5 (Int32, DbType.Int32)
-- x => x.Int > 5 && x.Int <= 10
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" > @0) AND ("Int" <= @1))
--   @0 = 5 (Int32, DbType.Int32)
--   @1 = 10 (Int32, DbType.Int32)
-- x => x.Int == x.DefaultInt
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = "DefaultInt")
-- x => x.Int + 1 > 5
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" + @0) > @1)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 5 (Int32, DbType.Int32)
-- x => 5 < x.Int
SELECT "Id" 
FROM "EveryType"
WHERE (@0 < "Int")
--   @0 = 5 (Int32, DbType.Int32)

-- MySql
-- x => x.Int == 5
SELECT `Id` 
FROM `EveryType`
WHERE (`Int` = @0)
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => x.Int != 5
SELECT `Id` 
FROM `EveryType`
WHERE (`Int` <> @0)
--   @0 = 5 (Int32, MySqlDbType.Int32)
-- x => x.Int > 5 && x.Int <= 10
SELECT `Id` 
FROM `EveryType`
WHERE ((`Int` > @0) AND (`Int` <= @1))
--   @0 = 5 (Int32, MySqlDbType.Int32)
--   @1 = 10 (Int32, MySqlDbType.Int32)
-- x => x.Int == x.DefaultInt
SELECT `Id` 
FROM `EveryType`
WHERE (`Int` = `DefaultInt`)
-- x => x.Int + 1 > 5
SELECT `Id` 
FROM `EveryType`
WHERE ((`Int` + @0) > @1)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 5 (Int32, MySqlDbType.Int32)
-- x => 5 < x.Int
SELECT `Id` 
FROM `EveryType`
WHERE (@0 < `Int`)
--   @0 = 5 (Int32, MySqlDbType.Int32)

-- PostgreSql
-- x => x.Int == 5
SELECT "id" 
FROM "every_type"
WHERE ("int" = :0)
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => x.Int != 5
SELECT "id" 
FROM "every_type"
WHERE ("int" <> :0)
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
-- x => x.Int > 5 && x.Int <= 10
SELECT "id" 
FROM "every_type"
WHERE (("int" > :0) AND ("int" <= :1))
--   :0 = 5 (Int32, NpgsqlDbType.Integer)
--   :1 = 10 (Int32, NpgsqlDbType.Integer)
-- x => x.Int == x.DefaultInt
SELECT "id" 
FROM "every_type"
WHERE ("int" = "default_int")
-- x => x.Int + 1 > 5
SELECT "id" 
FROM "every_type"
WHERE (("int" + :0) > :1)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 5 (Int32, NpgsqlDbType.Integer)
-- x => 5 < x.Int
SELECT "id" 
FROM "every_type"
WHERE (:0 < "int")
--   :0 = 5 (Int32, NpgsqlDbType.Integer)

-- SqlServer
-- x => x.Int == 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = @0)
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => x.Int != 5
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" <> @0)
--   @0 = 5 (Int32, SqlDbType.Int)
-- x => x.Int > 5 && x.Int <= 10
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" > @0) AND ("Int" <= @1))
--   @0 = 5 (Int32, SqlDbType.Int)
--   @1 = 10 (Int32, SqlDbType.Int)
-- x => x.Int == x.DefaultInt
SELECT "Id" 
FROM "EveryType"
WHERE ("Int" = "DefaultInt")
-- x => x.Int + 1 > 5
SELECT "Id" 
FROM "EveryType"
WHERE (("Int" + @0) > @1)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 5 (Int32, SqlDbType.Int)
-- x => 5 < x.Int
SELECT "Id" 
FROM "EveryType"
WHERE (@0 < "Int")
--   @0 = 5 (Int32, SqlDbType.Int)

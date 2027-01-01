-- Sqlite
-- x => x.Bool
SELECT "Id" 
FROM "EveryType"
WHERE "Bool"=1
-- x => !x.Bool
SELECT "Id" 
FROM "EveryType"
WHERE "Bool"=0
-- x => x.Bool == false
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool" = @0)
--   @0 = 0 (Int32, DbType.Int32)
-- x => x.Bool == isEnabled
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool" = @0)
--   @0 = 1 (Int32, DbType.Int32)
-- x => x.Bool && x.Int > 1
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool"=1 AND ("Int" > @0))
--   @0 = 1 (Int32, DbType.Int32)
-- x => x.Bool || (x.Int > 1 && !x.Bool)
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool"=1 OR (("Int" > @0) AND "Bool"=0))
--   @0 = 1 (Int32, DbType.Int32)
-- x => !(x.Bool && x.Int > 1)
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("Bool"=1 AND ("Int" > @0)))
--   @0 = 1 (Int32, DbType.Int32)
-- x => true
SELECT "Id" 
FROM "EveryType"
WHERE (1=1)
-- x => false
SELECT "Id" 
FROM "EveryType"
WHERE (1=0)

-- MySql
-- x => x.Bool
SELECT `Id` 
FROM `EveryType`
WHERE `Bool`=1
-- x => !x.Bool
SELECT `Id` 
FROM `EveryType`
WHERE `Bool`=0
-- x => x.Bool == false
SELECT `Id` 
FROM `EveryType`
WHERE (`Bool` = @0)
--   @0 = False (Boolean, MySqlDbType.UByte)
-- x => x.Bool == isEnabled
SELECT `Id` 
FROM `EveryType`
WHERE (`Bool` = @0)
--   @0 = True (Boolean, MySqlDbType.UByte)
-- x => x.Bool && x.Int > 1
SELECT `Id` 
FROM `EveryType`
WHERE (`Bool`=1 AND (`Int` > @0))
--   @0 = 1 (Int32, MySqlDbType.Int32)
-- x => x.Bool || (x.Int > 1 && !x.Bool)
SELECT `Id` 
FROM `EveryType`
WHERE (`Bool`=1 OR ((`Int` > @0) AND `Bool`=0))
--   @0 = 1 (Int32, MySqlDbType.Int32)
-- x => !(x.Bool && x.Int > 1)
SELECT `Id` 
FROM `EveryType`
WHERE NOT ((`Bool`=1 AND (`Int` > @0)))
--   @0 = 1 (Int32, MySqlDbType.Int32)
-- x => true
SELECT `Id` 
FROM `EveryType`
WHERE (1=1)
-- x => false
SELECT `Id` 
FROM `EveryType`
WHERE (1=0)

-- PostgreSql
-- x => x.Bool
SELECT "id" 
FROM "every_type"
WHERE "bool"=True
-- x => !x.Bool
SELECT "id" 
FROM "every_type"
WHERE "bool"=False
-- x => x.Bool == false
SELECT "id" 
FROM "every_type"
WHERE ("bool" = :0)
--   :0 = False (Boolean, NpgsqlDbType.Boolean)
-- x => x.Bool == isEnabled
SELECT "id" 
FROM "every_type"
WHERE ("bool" = :0)
--   :0 = True (Boolean, NpgsqlDbType.Boolean)
-- x => x.Bool && x.Int > 1
SELECT "id" 
FROM "every_type"
WHERE ("bool"=True AND ("int" > :0))
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
-- x => x.Bool || (x.Int > 1 && !x.Bool)
SELECT "id" 
FROM "every_type"
WHERE ("bool"=True OR (("int" > :0) AND "bool"=False))
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
-- x => !(x.Bool && x.Int > 1)
SELECT "id" 
FROM "every_type"
WHERE NOT (("bool"=True AND ("int" > :0)))
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
-- x => true
SELECT "id" 
FROM "every_type"
WHERE (1=1)
-- x => false
SELECT "id" 
FROM "every_type"
WHERE (1=0)

-- SqlServer
-- x => x.Bool
SELECT "Id" 
FROM "EveryType"
WHERE "Bool"=1
-- x => !x.Bool
SELECT "Id" 
FROM "EveryType"
WHERE "Bool"=0
-- x => x.Bool == false
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool" = @0)
--   @0 = False (Boolean, SqlDbType.Bit)
-- x => x.Bool == isEnabled
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool" = @0)
--   @0 = True (Boolean, SqlDbType.Bit)
-- x => x.Bool && x.Int > 1
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool"=1 AND ("Int" > @0))
--   @0 = 1 (Int32, SqlDbType.Int)
-- x => x.Bool || (x.Int > 1 && !x.Bool)
SELECT "Id" 
FROM "EveryType"
WHERE ("Bool"=1 OR (("Int" > @0) AND "Bool"=0))
--   @0 = 1 (Int32, SqlDbType.Int)
-- x => !(x.Bool && x.Int > 1)
SELECT "Id" 
FROM "EveryType"
WHERE NOT (("Bool"=1 AND ("Int" > @0)))
--   @0 = 1 (Int32, SqlDbType.Int)
-- x => true
SELECT "Id" 
FROM "EveryType"
WHERE (1=1)
-- x => false
SELECT "Id" 
FROM "EveryType"
WHERE (1=0)

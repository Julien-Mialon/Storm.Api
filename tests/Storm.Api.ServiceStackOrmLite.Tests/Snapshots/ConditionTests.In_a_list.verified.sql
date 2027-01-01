-- Sqlite
-- x => Sql.In(x.Int, 1, 2)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 2 (Int32, DbType.Int32)
-- x => Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1,@2)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 2 (Int32, DbType.Int32)
--   @2 = 3 (Int32, DbType.Int32)
-- x => !Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE NOT ("Int" IN (@0,@1,@2))
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 2 (Int32, DbType.Int32)
--   @2 = 3 (Int32, DbType.Int32)
-- x => numbers.Contains(x.Int)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1,@2)
--   @0 = 1 (Int32, DbType.Int32)
--   @1 = 2 (Int32, DbType.Int32)
--   @2 = 3 (Int32, DbType.Int32)
-- x => Sql.In(x.Color, colors)
SELECT "Id" 
FROM "EveryType"
WHERE "Color" IN (@0,@1)
--   @0 = 'Red' (String, DbType.String, size 8000)
--   @1 = 'Blue' (String, DbType.String, size 8000)
-- x => Sql.In(x.Id, ids)
SELECT "Id" 
FROM "EveryType"
WHERE "Id" IN (@0,@1)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, DbType.Guid)
--   @1 = 99999999-8888-6666-7777-555555555555 (Guid, DbType.Guid)
-- x => Sql.In(x.Text, "a", "b")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" IN (@0,@1)
--   @0 = 'a' (String, DbType.String, size 4000)
--   @1 = 'b' (String, DbType.String, size 4000)

-- MySql
-- x => Sql.In(x.Int, 1, 2)
SELECT `Id` 
FROM `EveryType`
WHERE `Int` IN (@0,@1)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 2 (Int32, MySqlDbType.Int32)
-- x => Sql.In(x.Int, numbers)
SELECT `Id` 
FROM `EveryType`
WHERE `Int` IN (@0,@1,@2)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 2 (Int32, MySqlDbType.Int32)
--   @2 = 3 (Int32, MySqlDbType.Int32)
-- x => !Sql.In(x.Int, numbers)
SELECT `Id` 
FROM `EveryType`
WHERE NOT (`Int` IN (@0,@1,@2))
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 2 (Int32, MySqlDbType.Int32)
--   @2 = 3 (Int32, MySqlDbType.Int32)
-- x => numbers.Contains(x.Int)
SELECT `Id` 
FROM `EveryType`
WHERE `Int` IN (@0,@1,@2)
--   @0 = 1 (Int32, MySqlDbType.Int32)
--   @1 = 2 (Int32, MySqlDbType.Int32)
--   @2 = 3 (Int32, MySqlDbType.Int32)
-- x => Sql.In(x.Color, colors)
SELECT `Id` 
FROM `EveryType`
WHERE `Color` IN (@0,@1)
--   @0 = 'Red' (String, MySqlDbType.VarChar, size 3)
--   @1 = 'Blue' (String, MySqlDbType.VarChar, size 4)
-- x => Sql.In(x.Id, ids)
SELECT `Id` 
FROM `EveryType`
WHERE `Id` IN (@0,@1)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, MySqlDbType.Guid)
--   @1 = 99999999-8888-6666-7777-555555555555 (Guid, MySqlDbType.Guid)
-- x => Sql.In(x.Text, "a", "b")
SELECT `Id` 
FROM `EveryType`
WHERE `Text` IN (@0,@1)
--   @0 = 'a' (String, MySqlDbType.VarChar, size 1)
--   @1 = 'b' (String, MySqlDbType.VarChar, size 1)

-- PostgreSql
-- x => Sql.In(x.Int, 1, 2)
SELECT "id" 
FROM "every_type"
WHERE "int" IN (:0,:1)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)
-- x => Sql.In(x.Int, numbers)
SELECT "id" 
FROM "every_type"
WHERE "int" IN (:0,:1,:2)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)
--   :2 = 3 (Int32, NpgsqlDbType.Integer)
-- x => !Sql.In(x.Int, numbers)
SELECT "id" 
FROM "every_type"
WHERE NOT ("int" IN (:0,:1,:2))
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)
--   :2 = 3 (Int32, NpgsqlDbType.Integer)
-- x => numbers.Contains(x.Int)
SELECT "id" 
FROM "every_type"
WHERE "int" IN (:0,:1,:2)
--   :0 = 1 (Int32, NpgsqlDbType.Integer)
--   :1 = 2 (Int32, NpgsqlDbType.Integer)
--   :2 = 3 (Int32, NpgsqlDbType.Integer)
-- x => Sql.In(x.Color, colors)
SELECT "id" 
FROM "every_type"
WHERE "color" IN (:0,:1)
--   :0 = 'Red' (String, NpgsqlDbType.Text, size 8000)
--   :1 = 'Blue' (String, NpgsqlDbType.Text, size 8000)
-- x => Sql.In(x.Id, ids)
SELECT "id" 
FROM "every_type"
WHERE "id" IN (:0,:1)
--   :0 = 11111111-2222-3333-4444-555555555555 (Guid, NpgsqlDbType.Uuid)
--   :1 = 99999999-8888-6666-7777-555555555555 (Guid, NpgsqlDbType.Uuid)
-- x => Sql.In(x.Text, "a", "b")
SELECT "id" 
FROM "every_type"
WHERE "text" IN (:0,:1)
--   :0 = 'a' (String, NpgsqlDbType.Text, size 4000)
--   :1 = 'b' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- x => Sql.In(x.Int, 1, 2)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 2 (Int32, SqlDbType.Int)
-- x => Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1,@2)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 2 (Int32, SqlDbType.Int)
--   @2 = 3 (Int32, SqlDbType.Int)
-- x => !Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE NOT ("Int" IN (@0,@1,@2))
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 2 (Int32, SqlDbType.Int)
--   @2 = 3 (Int32, SqlDbType.Int)
-- x => numbers.Contains(x.Int)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (@0,@1,@2)
--   @0 = 1 (Int32, SqlDbType.Int)
--   @1 = 2 (Int32, SqlDbType.Int)
--   @2 = 3 (Int32, SqlDbType.Int)
-- x => Sql.In(x.Color, colors)
SELECT "Id" 
FROM "EveryType"
WHERE "Color" IN (@0,@1)
--   @0 = 'Red' (String, SqlDbType.NVarChar, size 3)
--   @1 = 'Blue' (String, SqlDbType.NVarChar, size 4)
-- x => Sql.In(x.Id, ids)
SELECT "Id" 
FROM "EveryType"
WHERE "Id" IN (@0,@1)
--   @0 = 11111111-2222-3333-4444-555555555555 (Guid, SqlDbType.UniqueIdentifier)
--   @1 = 99999999-8888-6666-7777-555555555555 (Guid, SqlDbType.UniqueIdentifier)
-- x => Sql.In(x.Text, "a", "b")
SELECT "Id" 
FROM "EveryType"
WHERE "Text" IN (@0,@1)
--   @0 = 'a' (String, SqlDbType.NVarChar, size 4000)
--   @1 = 'b' (String, SqlDbType.NVarChar, size 4000)

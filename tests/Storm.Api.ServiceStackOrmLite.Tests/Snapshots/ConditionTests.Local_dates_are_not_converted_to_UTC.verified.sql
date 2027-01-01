-- Sqlite
-- x => x.DateTime > date
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.0000000 Local (DateTime, DbType.DateTime)

-- MySql
-- x => x.DateTime > date
SELECT `Id` 
FROM `EveryType`
WHERE (`DateTime` > @0)
--   @0 = 2026-02-03T04:05:06.0000000 Local (DateTime, MySqlDbType.DateTime)

-- PostgreSql
-- x => x.DateTime > date
SELECT "id" 
FROM "every_type"
WHERE ("date_time" > :0)
--   :0 = 2026-02-03T04:05:06.0000000 Local (DateTime, NpgsqlDbType.Timestamp)

-- SqlServer
-- x => x.DateTime > date
SELECT "Id" 
FROM "EveryType"
WHERE ("DateTime" > @0)
--   @0 = 2026-02-03T04:05:06.0000000 Local (DateTime, SqlDbType.DateTime)

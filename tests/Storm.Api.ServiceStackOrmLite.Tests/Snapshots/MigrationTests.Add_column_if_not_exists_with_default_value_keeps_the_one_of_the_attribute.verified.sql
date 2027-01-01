-- Sqlite
-- missing
PRAGMA table_info('EveryType')
ALTER TABLE "EveryType" ADD COLUMN "DefaultInt" INTEGER NOT NULL DEFAULT (5);
-- existing
PRAGMA table_info('EveryType')

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'EveryType' (String, MySqlDbType.VarChar, size 9)
--   columnName = 'DefaultInt' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)
ALTER TABLE `EveryType` ADD COLUMN `DefaultInt` INT(11) NOT NULL DEFAULT 5;
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'EveryType' (String, MySqlDbType.VarChar, size 9)
--   columnName = 'DefaultInt' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)

-- PostgreSql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'every_type' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'default_int' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)
ALTER TABLE "every_type" ADD COLUMN "default_int" INTEGER NOT NULL DEFAULT (5);
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'every_type' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'default_int' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'EveryType' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'DefaultInt' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)
ALTER TABLE "EveryType" ADD "DefaultInt" INTEGER NOT NULL DEFAULT (5);
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'EveryType' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'DefaultInt' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)

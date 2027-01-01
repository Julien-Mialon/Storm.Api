-- Sqlite
-- missing
PRAGMA table_info('Users')
ALTER TABLE "Users" ADD COLUMN "DisplayName" NVARCHAR(8000) NULL;
-- existing
PRAGMA table_info('Users')

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'DisplayName' (String, MySqlDbType.VarChar, size 11)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)
ALTER TABLE `Users` ADD COLUMN `DisplayName` NVARCHAR(255) NULL;
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'DisplayName' (String, MySqlDbType.VarChar, size 11)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)

-- PostgreSql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'DisplayName' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)
ALTER TABLE "Users" ADD COLUMN "display_name" TEXT NULL;
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'DisplayName' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'DisplayName' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)
ALTER TABLE "Users" ADD "DisplayName" NVARCHAR(4000) NULL;
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'DisplayName' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)

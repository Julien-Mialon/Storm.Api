-- Sqlite
-- missing
PRAGMA table_info('Users')
-- existing
PRAGMA table_info('Users')
ALTER TABLE "Users" DROP COLUMN "LoginCount";

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'LoginCount' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'LoginCount' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)
ALTER TABLE `Users` DROP COLUMN `LoginCount`;

-- PostgreSql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'LoginCount' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'LoginCount' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)
ALTER TABLE "Users" DROP COLUMN "login_count";

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'LoginCount' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'LoginCount' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)
ALTER TABLE "Users" DROP COLUMN "LoginCount";

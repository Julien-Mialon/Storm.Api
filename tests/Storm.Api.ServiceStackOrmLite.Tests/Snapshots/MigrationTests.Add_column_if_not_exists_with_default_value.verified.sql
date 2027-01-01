-- Sqlite
-- missing
PRAGMA table_info('Users')
ALTER TABLE "Users" ADD COLUMN "LoginCount" INTEGER NOT NULL DEFAULT (0);
-- existing
PRAGMA table_info('Users')

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'LoginCount' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)
ALTER TABLE `Users` ADD COLUMN `LoginCount` INT(11) NOT NULL DEFAULT 0;
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName AND TABLE_SCHEMA = @schema
--   tableName = 'Users' (String, MySqlDbType.VarChar, size 5)
--   columnName = 'LoginCount' (String, MySqlDbType.VarChar, size 10)
--   schema = 'storm' (String, MySqlDbType.VarChar, size 5)

-- PostgreSql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'login_count' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)
ALTER TABLE "Users" ADD COLUMN "login_count" INTEGER NOT NULL DEFAULT (0);
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, NpgsqlDbType.Text, size 4000)
--   columnName = 'login_count' (String, NpgsqlDbType.Text, size 4000)
--   schema = NULL (DBNull, NpgsqlDbType.Text, size 4000)

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'LoginCount' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)
ALTER TABLE "Users" ADD "LoginCount" INTEGER NOT NULL CONSTRAINT "DF_Users_LoginCount" DEFAULT (0);
ALTER TABLE "Users" DROP CONSTRAINT "DF_Users_LoginCount";
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tableName AND COLUMN_NAME = @columnName
--   tableName = 'Users' (String, SqlDbType.NVarChar, size 4000)
--   columnName = 'LoginCount' (String, SqlDbType.NVarChar, size 4000)
--   schema = NULL (DBNull, SqlDbType.NVarChar, size 4000)

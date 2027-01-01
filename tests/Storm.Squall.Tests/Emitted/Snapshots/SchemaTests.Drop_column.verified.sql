-- Sqlite
ALTER TABLE "users" DROP COLUMN "OldColumn"

-- MySql
ALTER TABLE `users` DROP COLUMN `OldColumn`

-- PostgreSql
ALTER TABLE "users" DROP COLUMN "OldColumn"

-- SqlServer
SELECT constraints.name FROM sys.default_constraints constraints INNER JOIN sys.columns columns ON columns.object_id = constraints.parent_object_id AND columns.column_id = constraints.parent_column_id WHERE constraints.parent_object_id = OBJECT_ID(@p0) AND columns.name = @p1
--   @p0 = String [users]
--   @p1 = String OldColumn
ALTER TABLE [users] DROP CONSTRAINT [42]
ALTER TABLE [users] DROP COLUMN [OldColumn]


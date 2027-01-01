-- Sqlite
CREATE INDEX "idx_Users_DisplayName" ON "Users"("DisplayName");
CREATE UNIQUE INDEX "custom_index" ON "Users"("DisplayName");
DROP INDEX IF EXISTS "custom_index";

-- MySql
CREATE INDEX `idx_Users_DisplayName` ON `Users`(`DisplayName`);
CREATE UNIQUE INDEX `custom_index` ON `Users`(`DisplayName`);
DROP INDEX `custom_index` ON `Users`

-- PostgreSql
CREATE INDEX "idx_Users_DisplayName" ON "Users"("display_name");
CREATE UNIQUE INDEX "custom_index" ON "Users"("display_name");
DROP INDEX IF EXISTS "custom_index";

-- SqlServer
CREATE INDEX "idx_Users_DisplayName" ON "Users"("DisplayName");
CREATE UNIQUE INDEX "custom_index" ON "Users"("DisplayName");
DROP INDEX IF EXISTS "custom_index" ON "Users";

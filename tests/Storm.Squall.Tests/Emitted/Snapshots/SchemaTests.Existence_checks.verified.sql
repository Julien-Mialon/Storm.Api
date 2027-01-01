-- Sqlite
SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @p0
--   @p0 = String Product
SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @p0
--   @p0 = String crm_contacts
SELECT COUNT(*) FROM pragma_table_info(@p0) WHERE name = @p1
--   @p0 = String Product
--   @p1 = String Name

-- MySql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @p0
--   @p0 = String Product
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @p0
--   @p0 = String crm_contacts
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = @p0 AND COLUMN_NAME = @p1
--   @p0 = String Product
--   @p1 = String Name

-- PostgreSql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = CURRENT_SCHEMA() AND TABLE_NAME = @p0
--   @p0 = String product
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = @p0 AND TABLE_NAME = @p1
--   @p0 = String crm
--   @p1 = String contacts
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = CURRENT_SCHEMA() AND TABLE_NAME = @p0 AND COLUMN_NAME = @p1
--   @p0 = String product
--   @p1 = String Name

-- SqlServer
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = SCHEMA_NAME() AND TABLE_NAME = @p0
--   @p0 = String Product
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA = @p0 AND TABLE_NAME = @p1
--   @p0 = String crm
--   @p1 = String contacts
SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA = SCHEMA_NAME() AND TABLE_NAME = @p0 AND COLUMN_NAME = @p1
--   @p0 = String Product
--   @p1 = String Name


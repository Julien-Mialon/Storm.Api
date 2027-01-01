-- Sqlite
-- missing
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Users' COLLATE NOCASE
DROP TABLE IF EXISTS Users
-- existing
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Users' COLLATE NOCASE
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Users' COLLATE NOCASE
DROP TABLE "Users"
DROP TABLE IF EXISTS Users

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'storm'
DROP TABLE IF EXISTS Users
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'storm'
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'storm'
DROP TABLE `Users`
DROP TABLE IF EXISTS Users

-- PostgreSql
-- missing
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'Users' AND relkind = 'r' AND nspname = 'public'
DROP TABLE IF EXISTS Users
-- existing
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'Users' AND relkind = 'r' AND nspname = 'public'
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'Users' AND relkind = 'r' AND nspname = 'public'
DROP TABLE "Users"
DROP TABLE IF EXISTS Users

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Users' AND TABLE_SCHEMA <> 'Security'
DROP TABLE IF EXISTS Users
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Users' AND TABLE_SCHEMA <> 'Security'
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Users' AND TABLE_SCHEMA <> 'Security'
DROP TABLE "Users"
DROP TABLE IF EXISTS Users

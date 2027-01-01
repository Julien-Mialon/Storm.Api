-- Sqlite
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Migrations' COLLATE NOCASE
CREATE TABLE "Migrations" 
(
  "Id" CHAR(36) PRIMARY KEY, 
  "Number" INTEGER NOT NULL, 
  "Module" NVARCHAR(200) NULL, 
  "MigrationDate" VARCHAR(8000) NOT NULL 
);
CREATE INDEX idx_migrations_number ON "Migrations" ("Number");
CREATE INDEX idx_migrations_module ON "Migrations" ("Module");
-- TRANSACTION BEGIN
SELECT "Id", "Number", "Module", "MigrationDate" 
FROM "Migrations"
WHERE ("Module" = @0)
ORDER BY "Number" DESC
LIMIT 1
--   @0 = 'Empty' (String, DbType.String, size 4000)
INSERT INTO "Migrations" ("Id","Number","Module","MigrationDate") VALUES (@Id,@Number,@Module,@MigrationDate)
--   @Id = generated v7 (Guid, DbType.Guid)
--   @Number = 1 (Int32, DbType.Int32)
--   @Module = 'Empty' (String, DbType.String, size 4000)
--   @MigrationDate = 2026-02-03T04:05:06.7891234 Unspecified (DateTime, DbType.DateTime)
-- TRANSACTION COMMIT

-- MySql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Migrations' AND TABLE_SCHEMA = 'storm'
CREATE TABLE `Migrations` 
(
  `Id` CHAR(36) PRIMARY KEY, 
  `Number` INT(11) NOT NULL, 
  `Module` NVARCHAR(200) NULL, 
  `MigrationDate` DATETIME NOT NULL 
);
CREATE INDEX idx_migrations_number ON `Migrations` (`Number`);
CREATE INDEX idx_migrations_module ON `Migrations` (`Module`);
-- TRANSACTION BEGIN
SELECT `Id`, `Number`, `Module`, `MigrationDate` 
FROM `Migrations`
WHERE (`Module` = @0)
ORDER BY `Number` DESC
LIMIT 1
--   @0 = 'Empty' (String, MySqlDbType.VarChar, size 5)
INSERT INTO `Migrations` (`Id`,`Number`,`Module`,`MigrationDate`) VALUES (@Id,@Number,@Module,@MigrationDate)
--   @Id = generated v7 (Guid, MySqlDbType.Guid)
--   @Number = 1 (Int32, MySqlDbType.Int32)
--   @Module = 'Empty' (String, MySqlDbType.VarChar, size 5)
--   @MigrationDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, MySqlDbType.DateTime)
-- TRANSACTION COMMIT

-- PostgreSql
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'Migrations' AND relkind = 'r' AND nspname = 'public'
CREATE TABLE "Migrations" 
(
  "id" UUID PRIMARY KEY, 
  "number" INTEGER NOT NULL, 
  "module" VARCHAR(200) NULL, 
  "migration_date" timestamp NOT NULL 
);
CREATE INDEX idx_migrations_number ON "Migrations" ("number");
CREATE INDEX idx_migrations_module ON "Migrations" ("module");
-- TRANSACTION BEGIN
SELECT "id", "number", "module", "migration_date" 
FROM "Migrations"
WHERE ("module" = :0)
ORDER BY "number" DESC
LIMIT 1
--   :0 = 'Empty' (String, NpgsqlDbType.Text, size 4000)
INSERT INTO "Migrations" ("id","number","module","migration_date") VALUES (:Id,:Number,:Module,:MigrationDate)
--   :Id = generated v7 (Guid, NpgsqlDbType.Uuid)
--   :Number = 1 (Int32, NpgsqlDbType.Integer)
--   :Module = 'Empty' (String, NpgsqlDbType.Text, size 4000)
--   :MigrationDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, NpgsqlDbType.Timestamp)
-- TRANSACTION COMMIT

-- SqlServer
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Migrations' AND TABLE_SCHEMA <> 'Security'
CREATE TABLE "Migrations" 
(
  "Id" UniqueIdentifier PRIMARY KEY, 
  "Number" INTEGER NOT NULL, 
  "Module" NVARCHAR(200) NULL, 
  "MigrationDate" DATETIME NOT NULL 
);
CREATE INDEX idx_migrations_number ON "Migrations" ("Number");
CREATE INDEX idx_migrations_module ON "Migrations" ("Module");
-- TRANSACTION BEGIN
SELECT TOP 1 "Id", "Number", "Module", "MigrationDate" 
FROM "Migrations"
WHERE ("Module" = @0)
ORDER BY "Number" DESC
--   @0 = 'Empty' (String, SqlDbType.NVarChar)
INSERT INTO "Migrations" ("Id","Number","Module","MigrationDate") VALUES (@Id,@Number,@Module,@MigrationDate)
--   @Id = generated v8 (Guid, SqlDbType.UniqueIdentifier)
--   @Number = 1 (Int32, SqlDbType.Int)
--   @Module = 'Empty' (String, SqlDbType.NVarChar, size 4000)
--   @MigrationDate = 2026-02-03T04:05:06.7891234 Utc (DateTime, SqlDbType.DateTime)
-- TRANSACTION COMMIT

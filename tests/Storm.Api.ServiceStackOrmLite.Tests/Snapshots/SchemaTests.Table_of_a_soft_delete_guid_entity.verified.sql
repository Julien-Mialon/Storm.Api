-- Sqlite
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Users' COLLATE NOCASE
CREATE TABLE "Users" 
(
  "Email" NVARCHAR(200) NULL, 
  "DisplayName" NVARCHAR(8000) NULL, 
  "LoginCount" INTEGER NOT NULL, 
  "IsAdmin" INTEGER NOT NULL, 
  "Id" CHAR(36) PRIMARY KEY, 
  "EntityCreatedDate" VARCHAR(8000) NOT NULL, 
  "EntityUpdatedDate" VARCHAR(8000) NULL, 
  "IsDeleted" INTEGER NOT NULL, 
  "EntityDeletedDate" VARCHAR(8000) NULL 
);
CREATE INDEX idx_users_email ON "Users" ("Email");
CREATE INDEX idx_users_isdeleted ON "Users" ("IsDeleted");

-- MySql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Users' AND TABLE_SCHEMA = 'storm'
CREATE TABLE `Users` 
(
  `Email` NVARCHAR(200) NULL, 
  `DisplayName` NVARCHAR(255) NULL, 
  `LoginCount` INT(11) NOT NULL, 
  `IsAdmin` tinyint(1) NOT NULL, 
  `Id` CHAR(36) PRIMARY KEY, 
  `EntityCreatedDate` DATETIME NOT NULL, 
  `EntityUpdatedDate` DATETIME NULL, 
  `IsDeleted` tinyint(1) NOT NULL, 
  `EntityDeletedDate` DATETIME NULL 
);
CREATE INDEX idx_users_email ON `Users` (`Email`);
CREATE INDEX idx_users_isdeleted ON `Users` (`IsDeleted`);

-- PostgreSql
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'Users' AND relkind = 'r' AND nspname = 'public'
CREATE TABLE "Users" 
(
  "email" VARCHAR(200) NULL, 
  "display_name" TEXT NULL, 
  "login_count" INTEGER NOT NULL, 
  "is_admin" BOOLEAN NOT NULL, 
  "id" UUID PRIMARY KEY, 
  "entity_created_date" timestamp NOT NULL, 
  "entity_updated_date" timestamp NULL, 
  "is_deleted" BOOLEAN NOT NULL, 
  "entity_deleted_date" timestamp NULL 
);
CREATE INDEX idx_users_email ON "Users" ("email");
CREATE INDEX idx_users_isdeleted ON "Users" ("is_deleted");

-- SqlServer
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Users' AND TABLE_SCHEMA <> 'Security'
CREATE TABLE "Users" 
(
  "Id" UniqueIdentifier PRIMARY KEY, 
  "Email" NVARCHAR(200) NULL, 
  "DisplayName" NVARCHAR(4000) NULL, 
  "LoginCount" INTEGER NOT NULL, 
  "IsAdmin" BIT NOT NULL, 
  "IsDeleted" BIT NOT NULL, 
  "EntityCreatedDate" DATETIME NOT NULL, 
  "EntityUpdatedDate" DATETIME NULL, 
  "EntityDeletedDate" DATETIME NULL 
);
CREATE INDEX idx_users_email ON "Users" ("Email");
CREATE INDEX idx_users_isdeleted ON "Users" ("IsDeleted");

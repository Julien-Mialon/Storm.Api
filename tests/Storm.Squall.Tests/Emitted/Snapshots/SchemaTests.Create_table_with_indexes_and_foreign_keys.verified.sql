-- Sqlite
CREATE TABLE "users" (
	"Id" CHAR(36) NOT NULL PRIMARY KEY,
	"Email" NVARCHAR(8000) NOT NULL,
	"DisplayName" NVARCHAR(8000) NULL,
	"LoginCount" INTEGER NOT NULL,
	"LastLoginDate" VARCHAR(8000) NULL,
	"UpdatedBy" NVARCHAR(8000) NULL,
	"DeletedBy" NVARCHAR(8000) NULL,
	"IsDeleted" INTEGER NOT NULL,
	"EntityCreatedDate" VARCHAR(8000) NOT NULL,
	"EntityUpdatedDate" VARCHAR(8000) NULL,
	"EntityDeletedDate" VARCHAR(8000) NULL
)
CREATE INDEX "idx_users_email" ON "users" ("Email")
CREATE INDEX "idx_users_isdeleted" ON "users" ("IsDeleted")
CREATE TABLE "orders" (
	"Id" CHAR(36) NOT NULL PRIMARY KEY,
	"CreatorId" CHAR(36) NOT NULL,
	"ApproverId" CHAR(36) NULL,
	"Status" VARCHAR(255) NOT NULL,
	"Total" DECIMAL(18,12) NOT NULL,
	"IsDeleted" INTEGER NOT NULL,
	"EntityCreatedDate" VARCHAR(8000) NOT NULL,
	"EntityUpdatedDate" VARCHAR(8000) NULL,
	"EntityDeletedDate" VARCHAR(8000) NULL,
	CONSTRAINT "FK_orders_users_CreatorId" FOREIGN KEY ("CreatorId") REFERENCES "users" ("Id")
)
CREATE INDEX "idx_orders_isdeleted" ON "orders" ("IsDeleted")

-- MySql
CREATE TABLE `users` (
	`Id` CHAR(36) NOT NULL PRIMARY KEY,
	`Email` NVARCHAR(255) NOT NULL,
	`DisplayName` NVARCHAR(255) NULL,
	`LoginCount` INT(11) NOT NULL,
	`LastLoginDate` DATETIME NULL,
	`UpdatedBy` NVARCHAR(255) NULL,
	`DeletedBy` NVARCHAR(255) NULL,
	`IsDeleted` TINYINT(1) NOT NULL,
	`EntityCreatedDate` DATETIME NOT NULL,
	`EntityUpdatedDate` DATETIME NULL,
	`EntityDeletedDate` DATETIME NULL
)
CREATE INDEX `idx_users_email` ON `users` (`Email`)
CREATE INDEX `idx_users_isdeleted` ON `users` (`IsDeleted`)
CREATE TABLE `orders` (
	`Id` CHAR(36) NOT NULL PRIMARY KEY,
	`CreatorId` CHAR(36) NOT NULL,
	`ApproverId` CHAR(36) NULL,
	`Status` VARCHAR(255) NOT NULL,
	`Total` DECIMAL(38,6) NOT NULL,
	`IsDeleted` TINYINT(1) NOT NULL,
	`EntityCreatedDate` DATETIME NOT NULL,
	`EntityUpdatedDate` DATETIME NULL,
	`EntityDeletedDate` DATETIME NULL,
	CONSTRAINT `FK_orders_users_CreatorId` FOREIGN KEY (`CreatorId`) REFERENCES `users` (`Id`)
)
CREATE INDEX `idx_orders_isdeleted` ON `orders` (`IsDeleted`)

-- PostgreSql
CREATE TABLE "users" (
	"id" UUID NOT NULL PRIMARY KEY,
	"email" TEXT NOT NULL,
	"display_name" TEXT NULL,
	"login_count" INTEGER NOT NULL,
	"last_login_date" TIMESTAMP NULL,
	"updated_by" TEXT NULL,
	"deleted_by" TEXT NULL,
	"is_deleted" BOOLEAN NOT NULL,
	"entity_created_date" TIMESTAMP NOT NULL,
	"entity_updated_date" TIMESTAMP NULL,
	"entity_deleted_date" TIMESTAMP NULL
)
CREATE INDEX "idx_users_email" ON "users" ("email")
CREATE INDEX "idx_users_isdeleted" ON "users" ("is_deleted")
CREATE TABLE "orders" (
	"id" UUID NOT NULL PRIMARY KEY,
	"creator_id" UUID NOT NULL,
	"approver_id" UUID NULL,
	"status" VARCHAR(255) NOT NULL,
	"total" DECIMAL(38,6) NOT NULL,
	"is_deleted" BOOLEAN NOT NULL,
	"entity_created_date" TIMESTAMP NOT NULL,
	"entity_updated_date" TIMESTAMP NULL,
	"entity_deleted_date" TIMESTAMP NULL,
	CONSTRAINT "FK_orders_users_CreatorId" FOREIGN KEY ("creator_id") REFERENCES "users" ("id")
)
CREATE INDEX "idx_orders_isdeleted" ON "orders" ("is_deleted")

-- SqlServer
CREATE TABLE [users] (
	[Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	[Email] NVARCHAR(4000) NOT NULL,
	[DisplayName] NVARCHAR(4000) NULL,
	[LoginCount] INTEGER NOT NULL,
	[LastLoginDate] DATETIME NULL,
	[UpdatedBy] NVARCHAR(4000) NULL,
	[DeletedBy] NVARCHAR(4000) NULL,
	[IsDeleted] BIT NOT NULL,
	[EntityCreatedDate] DATETIME NOT NULL,
	[EntityUpdatedDate] DATETIME NULL,
	[EntityDeletedDate] DATETIME NULL
)
CREATE INDEX [idx_users_email] ON [users] ([Email])
CREATE INDEX [idx_users_isdeleted] ON [users] ([IsDeleted])
CREATE TABLE [orders] (
	[Id] UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
	[CreatorId] UNIQUEIDENTIFIER NOT NULL,
	[ApproverId] UNIQUEIDENTIFIER NULL,
	[Status] VARCHAR(255) NOT NULL,
	[Total] DECIMAL(38,6) NOT NULL,
	[IsDeleted] BIT NOT NULL,
	[EntityCreatedDate] DATETIME NOT NULL,
	[EntityUpdatedDate] DATETIME NULL,
	[EntityDeletedDate] DATETIME NULL,
	CONSTRAINT [FK_orders_users_CreatorId] FOREIGN KEY ([CreatorId]) REFERENCES [users] ([Id])
)
CREATE INDEX [idx_orders_isdeleted] ON [orders] ([IsDeleted])


-- Sqlite
ALTER TABLE "users" ADD COLUMN "Email" NVARCHAR(8000) NOT NULL DEFAULT 'unknown'
CREATE INDEX "idx_users_email" ON "users" ("Email")
ALTER TABLE "EveryType" ADD COLUMN "ShortText" NVARCHAR(50) NOT NULL DEFAULT 'unknown'
CREATE UNIQUE INDEX "uidx_everytype_shorttext" ON "EveryType" ("ShortText")
ALTER TABLE "orders" ADD COLUMN "CreatorId" CHAR(36) NOT NULL DEFAULT X'00000000000000000000000000000000'

-- MySql
ALTER TABLE `users` ADD COLUMN `Email` NVARCHAR(255) NOT NULL DEFAULT 'unknown'
ALTER TABLE `users` ALTER COLUMN `Email` DROP DEFAULT
CREATE INDEX `idx_users_email` ON `users` (`Email`)
ALTER TABLE `EveryType` ADD COLUMN `ShortText` NVARCHAR(50) NOT NULL DEFAULT 'unknown'
ALTER TABLE `EveryType` ALTER COLUMN `ShortText` DROP DEFAULT
CREATE UNIQUE INDEX `uidx_everytype_shorttext` ON `EveryType` (`ShortText`)
ALTER TABLE `orders` ADD COLUMN `CreatorId` CHAR(36) NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000'
ALTER TABLE `orders` ALTER COLUMN `CreatorId` DROP DEFAULT
ALTER TABLE `orders` ADD CONSTRAINT `FK_orders_users_CreatorId` FOREIGN KEY (`CreatorId`) REFERENCES `users` (`Id`)

-- PostgreSql
ALTER TABLE "users" ADD COLUMN "email" TEXT NOT NULL DEFAULT 'unknown'
ALTER TABLE "users" ALTER COLUMN "email" DROP DEFAULT
CREATE INDEX "idx_users_email" ON "users" ("email")
ALTER TABLE "every_type" ADD COLUMN "short_text" VARCHAR(50) NOT NULL DEFAULT 'unknown'
ALTER TABLE "every_type" ALTER COLUMN "short_text" DROP DEFAULT
CREATE UNIQUE INDEX "uidx_everytype_shorttext" ON "every_type" ("short_text")
ALTER TABLE "orders" ADD COLUMN "creator_id" UUID NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000'
ALTER TABLE "orders" ALTER COLUMN "creator_id" DROP DEFAULT
ALTER TABLE "orders" ADD CONSTRAINT "FK_orders_users_CreatorId" FOREIGN KEY ("creator_id") REFERENCES "users" ("id")

-- SqlServer
ALTER TABLE [users] ADD [Email] NVARCHAR(4000) NOT NULL CONSTRAINT [DF_users_Email] DEFAULT (N'unknown')
ALTER TABLE [users] DROP CONSTRAINT [DF_users_Email]
CREATE INDEX [idx_users_email] ON [users] ([Email])
ALTER TABLE [EveryType] ADD [ShortText] NVARCHAR(50) NOT NULL CONSTRAINT [DF_EveryType_ShortText] DEFAULT (N'unknown')
ALTER TABLE [EveryType] DROP CONSTRAINT [DF_EveryType_ShortText]
CREATE UNIQUE INDEX [uidx_everytype_shorttext] ON [EveryType] ([ShortText])
ALTER TABLE [orders] ADD [CreatorId] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF_orders_CreatorId] DEFAULT (N'00000000-0000-0000-0000-000000000000')
ALTER TABLE [orders] DROP CONSTRAINT [DF_orders_CreatorId]
ALTER TABLE [orders] ADD CONSTRAINT [FK_orders_users_CreatorId] FOREIGN KEY ([CreatorId]) REFERENCES [users] ([Id])


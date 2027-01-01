-- Sqlite
ALTER TABLE "EveryType" ADD COLUMN "WithDefault" INTEGER NOT NULL DEFAULT (5)

-- MySql
ALTER TABLE `EveryType` ADD COLUMN `WithDefault` INT(11) NOT NULL DEFAULT 5

-- PostgreSql
ALTER TABLE "every_type" ADD COLUMN "with_default" INTEGER NOT NULL DEFAULT (5)

-- SqlServer
ALTER TABLE [EveryType] ADD [WithDefault] INTEGER NOT NULL DEFAULT (5)


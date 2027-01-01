-- Sqlite
ALTER TABLE "users" ADD COLUMN "LastLoginDate" VARCHAR(8000) NULL

-- MySql
ALTER TABLE `users` ADD COLUMN `LastLoginDate` DATETIME NULL

-- PostgreSql
ALTER TABLE "users" ADD COLUMN "last_login_date" TIMESTAMP NULL

-- SqlServer
ALTER TABLE [users] ADD [LastLoginDate] DATETIME NULL


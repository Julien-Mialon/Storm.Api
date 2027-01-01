-- Sqlite
CREATE TABLE "Product" (
	"Id" INTEGER PRIMARY KEY AUTOINCREMENT,
	"CollationId" CHAR(36) NOT NULL,
	"Name" NVARCHAR(50) NOT NULL,
	"UnitPrice" DECIMAL(18,12) NOT NULL,
	"EntityCreatedDate" VARCHAR(8000) NOT NULL,
	"EntityUpdatedDate" VARCHAR(8000) NULL
)
CREATE TABLE "crm_contacts" (
	"Id" INTEGER PRIMARY KEY AUTOINCREMENT,
	"Phone" NVARCHAR(8000) NULL
)

-- MySql
CREATE TABLE `Product` (
	`Id` BIGINT PRIMARY KEY AUTO_INCREMENT,
	`CollationId` CHAR(36) NOT NULL,
	`Name` NVARCHAR(50) NOT NULL,
	`UnitPrice` DECIMAL(38,6) NOT NULL,
	`EntityCreatedDate` DATETIME NOT NULL,
	`EntityUpdatedDate` DATETIME NULL
)
CREATE TABLE `crm_contacts` (
	`Id` INT(11) PRIMARY KEY AUTO_INCREMENT,
	`Phone` NVARCHAR(255) NULL
)

-- PostgreSql
CREATE TABLE "product" (
	"id" BIGSERIAL PRIMARY KEY,
	"collation_id" UUID NOT NULL,
	"name" VARCHAR(50) NOT NULL,
	"unit_price" DECIMAL(38,6) NOT NULL,
	"entity_created_date" TIMESTAMP NOT NULL,
	"entity_updated_date" TIMESTAMP NULL
)
CREATE TABLE "crm"."contacts" (
	"id" SERIAL PRIMARY KEY,
	"phone" TEXT NULL
)

-- SqlServer
CREATE TABLE [Product] (
	[Id] BIGINT PRIMARY KEY IDENTITY(1,1),
	[CollationId] UNIQUEIDENTIFIER NOT NULL,
	[Name] NVARCHAR(50) NOT NULL,
	[UnitPrice] DECIMAL(38,6) NOT NULL,
	[EntityCreatedDate] DATETIME NOT NULL,
	[EntityUpdatedDate] DATETIME NULL
)
CREATE TABLE [crm].[contacts] (
	[Id] INTEGER PRIMARY KEY IDENTITY(1,1),
	[Phone] NVARCHAR(4000) NULL
)


-- Sqlite
CREATE INDEX "idx_product_name_unitprice" ON "Product" ("Name", "UnitPrice")
CREATE UNIQUE INDEX "unique_name" ON "Product" ("Name")
DROP INDEX "unique_name"
DROP INDEX "contact_phone"

-- MySql
CREATE INDEX `idx_product_name_unitprice` ON `Product` (`Name`, `UnitPrice`)
CREATE UNIQUE INDEX `unique_name` ON `Product` (`Name`)
DROP INDEX `unique_name` ON `Product`
DROP INDEX `contact_phone` ON `crm_contacts`

-- PostgreSql
CREATE INDEX "idx_product_name_unitprice" ON "product" ("name", "unit_price")
CREATE UNIQUE INDEX "unique_name" ON "product" ("name")
DROP INDEX "unique_name"
DROP INDEX "crm"."contact_phone"

-- SqlServer
CREATE INDEX [idx_product_name_unitprice] ON [Product] ([Name], [UnitPrice])
CREATE UNIQUE INDEX [unique_name] ON [Product] ([Name])
DROP INDEX [unique_name] ON [Product]
DROP INDEX [contact_phone] ON [crm].[contacts]


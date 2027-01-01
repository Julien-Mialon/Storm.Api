-- Sqlite
UPDATE "users" SET "UpdatedBy" = @p0, "EntityUpdatedDate" = "EntityCreatedDate"
--   @p0 = String import

-- MySql
UPDATE `users` SET `UpdatedBy` = @p0, `EntityUpdatedDate` = `EntityCreatedDate`
--   @p0 = String import

-- PostgreSql
UPDATE "users" SET "updated_by" = @p0, "entity_updated_date" = "entity_created_date"
--   @p0 = String import

-- SqlServer
UPDATE [users] SET [UpdatedBy] = @p0, [EntityUpdatedDate] = [EntityCreatedDate]
--   @p0 = String import

